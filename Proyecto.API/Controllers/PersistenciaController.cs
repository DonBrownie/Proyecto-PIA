using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto.API.Services;
using Proyecto.Datos.Data;
using Proyecto.Datos.Models;
using Proyecto.Datos.Repositories;
using Proyecto.Datos.Repositories.Interfaces;

namespace Proyecto.API.Controllers;

[ApiController]
[Route("api/persistencia")]
[Authorize]
public sealed class PersistenciaController : ControllerBase
{
    private readonly PersistenceState _state;
    private readonly ICancionRepository _canciones;
    private readonly DataSetCancionRepository _dataSet;
    private readonly DataSetUsuarioRepository _dataSetUsuarios;
    private readonly AppDbContext _context;
    private readonly CancionCsvImporter _csvImporter;

    public PersistenciaController(
        PersistenceState state,
        ICancionRepository canciones,
        DataSetCancionRepository dataSet,
        DataSetUsuarioRepository dataSetUsuarios,
        AppDbContext context,
        CancionCsvImporter csvImporter)
    {
        _state = state;
        _canciones = canciones;
        _dataSet = dataSet;
        _dataSetUsuarios = dataSetUsuarios;
        _context = context;
        _csvImporter = csvImporter;
    }

    [HttpGet("modo")]
    public IActionResult ObtenerModo()
    {
        return Ok(new { modo = _state.Mode });
    }

    [HttpPut("modo")]
    public async Task<IActionResult> CambiarModo([FromBody] CambiarModoDto dto, CancellationToken cancellationToken)
    {
        string modo;
        try
        {
            modo = PersistenceState.Normalize(dto.Modo);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }

        if (modo == _state.Mode)
        {
            return Ok(new { modo = _state.Mode });
        }

        if (modo == "MySql")
        {
            await _context.Database.MigrateAsync(cancellationToken);
            List<(Cancion Origen, Cancion Destino)> cancionesMigradas = await MigrarCancionesDataSetAMySqlAsync(cancellationToken);
            await ImportarUsuariosDataSetAMySqlAsync(cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            await SincronizarIdentidadesDataSetAsync(cancionesMigradas);
        }
        else if (_state.Mode == "MySql")
        {
            List<Cancion> canciones = await _context.Canciones.AsNoTracking().ToListAsync(cancellationToken);
            foreach (Cancion cancion in canciones)
            {
                cancion.MySqlId = cancion.Id;
            }

            await _dataSet.ImportarAsync(canciones);
            List<Usuario> usuarios = await _context.Usuarios.AsNoTracking().ToListAsync(cancellationToken);
            await _dataSetUsuarios.ImportarAsync(usuarios);
        }

        _state.Mode = modo;
        return Ok(new { modo = _state.Mode });
    }

    [HttpPost("importar-csv")]
    [RequestSizeLimit(50_000_000)]
    public async Task<IActionResult> ImportarCsv(IFormFile fichero, CancellationToken cancellationToken)
    {
        if (fichero is null || fichero.Length == 0)
        {
            return BadRequest(new { mensaje = "Selecciona un fichero CSV con datos." });
        }

        try
        {
            await using Stream stream = fichero.OpenReadStream();
            List<Cancion> canciones = await _csvImporter.LeerAsync(stream, cancellationToken);
            await _canciones.ImportarAsync(canciones);
            return Ok(new { importadas = canciones.Count, modo = _state.Mode });
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());

            return StatusCode(500, new
            {
                mensaje = ex.Message,
                errorInterno = ex.InnerException?.Message,
                detalle = ex.InnerException?.ToString()
            });
        }
    }

    [HttpPost("migrar-a-mysql")]
    public async Task<IActionResult> MigrarA_MySql(CancellationToken cancellationToken)
    {
        if (_state.Mode != "DataSet")
        {
            return BadRequest(new { mensaje = "Activa el modo DataSet antes de migrar sus datos a MySQL." });
        }

        List<Cancion> origen = await _dataSet.ObtenerTodasAsync();
        await _context.Database.MigrateAsync(cancellationToken);
        List<(Cancion Origen, Cancion Destino)> cancionesMigradas = await MigrarCancionesDataSetAMySqlAsync(cancellationToken);
        await ImportarUsuariosDataSetAMySqlAsync(cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        await SincronizarIdentidadesDataSetAsync(cancionesMigradas);
        _state.Mode = "MySql";
        return Ok(new { migradas = origen.Count, modo = _state.Mode });
    }

    private async Task<List<(Cancion Origen, Cancion Destino)>> MigrarCancionesDataSetAMySqlAsync(CancellationToken cancellationToken)
    {
        List<Cancion> origen = await _dataSet.ObtenerTodasAsync();
        var migradas = new List<(Cancion Origen, Cancion Destino)>(origen.Count);
        List<Cancion> existentes = await _context.Canciones.ToListAsync(cancellationToken);
        // MySqlId en DataSet es el Id real de la fila en MySQL, así que se busca por Id.
        var indiceMySql = existentes.ToDictionary(c => c.Id);
        var indiceDataset = existentes
            .Where(c => !string.IsNullOrWhiteSpace(c.DatasetId))
            .ToDictionary(c => c.DatasetId!, StringComparer.Ordinal);
        var indiceDatos = existentes
            .Where(c => string.IsNullOrWhiteSpace(c.DatasetId))
            .GroupBy(Clave, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(grupo => grupo.Key, grupo => grupo.First(), StringComparer.OrdinalIgnoreCase);

        foreach (Cancion cancion in origen)
        {
            if (cancion.MySqlId is int mySqlId && indiceMySql.TryGetValue(mySqlId, out Cancion? existentePorMySqlId))
            {
                Copiar(cancion, existentePorMySqlId);
                migradas.Add((cancion, existentePorMySqlId));
                continue;
            }

            if (!string.IsNullOrWhiteSpace(cancion.DatasetId) && indiceDataset.TryGetValue(cancion.DatasetId, out Cancion? existentePorDatasetId))
            {
                Copiar(cancion, existentePorDatasetId);
                migradas.Add((cancion, existentePorDatasetId));
                continue;
            }

            string clave = Clave(cancion);
            if (cancion.MySqlId is null && string.IsNullOrWhiteSpace(cancion.DatasetId) && indiceDatos.TryGetValue(clave, out Cancion? existentePorDatos))
            {
                Copiar(cancion, existentePorDatos);
                migradas.Add((cancion, existentePorDatos));
                continue;
            }

            Cancion nueva = Copiar(cancion, new Cancion());
            _context.Canciones.Add(nueva);
            migradas.Add((cancion, nueva));

            if (!string.IsNullOrWhiteSpace(nueva.DatasetId))
            {
                indiceDataset.TryAdd(nueva.DatasetId, nueva);
            }
            else
            {
                indiceDatos.TryAdd(clave, nueva);
            }
        }

        return migradas;
    }

    private async Task SincronizarIdentidadesDataSetAsync(IEnumerable<(Cancion Origen, Cancion Destino)> cancionesMigradas)
    {
        foreach ((Cancion origen, Cancion destino) in cancionesMigradas)
        {
            origen.MySqlId = destino.Id;
            await _dataSet.ActualizarAsync(origen);
        }
    }

    private async Task ImportarUsuariosDataSetAMySqlAsync(CancellationToken cancellationToken)
    {
        List<Usuario> usuariosMemoria = await _dataSetUsuarios.ObtenerTodosAsync();
        List<Usuario> usuariosMySql = await _context.Usuarios.ToListAsync(cancellationToken);
        var nombres = usuariosMySql.Select(u => u.NombreUsuario).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var correos = usuariosMySql.Select(u => u.Email).ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (Usuario usuario in usuariosMemoria)
        {
            if (nombres.Contains(usuario.NombreUsuario) || correos.Contains(usuario.Email))
            {
                continue;
            }

            nombres.Add(usuario.NombreUsuario);
            correos.Add(usuario.Email);
            _context.Usuarios.Add(new Usuario
            {
                NombreUsuario = usuario.NombreUsuario,
                Email = usuario.Email,
                PasswordHash = usuario.PasswordHash
            });
        }
    }

    private static string Clave(Cancion cancion)
    {
        return $"{cancion.Artista.Trim()}\u001f{cancion.Titulo.Trim()}\u001f{cancion.AlbumName.Trim()}\u001f{cancion.Genero.Trim()}";
    }

    private static Cancion Copiar(Cancion origen, Cancion destino)
    {
        destino.DatasetId = origen.DatasetId;
        destino.SpotifyId = origen.SpotifyId;
        destino.Artista = origen.Artista;
        destino.Titulo = origen.Titulo;
        destino.AlbumName = origen.AlbumName;
        destino.TimeSignature = origen.TimeSignature;
        destino.DuracionMs = origen.DuracionMs;
        destino.Explicita = origen.Explicita;
        destino.Anio = origen.Anio;
        destino.Popularidad = origen.Popularidad;
        destino.Bailabilidad = origen.Bailabilidad;
        destino.Energia = origen.Energia;
        destino.Tonalidad = origen.Tonalidad;
        destino.VolumenDb = origen.VolumenDb;
        destino.Modo = origen.Modo;
        destino.Habla = origen.Habla;
        destino.Acustica = origen.Acustica;
        destino.Instrumentalidad = origen.Instrumentalidad;
        destino.Directo = origen.Directo;
        destino.Valencia = origen.Valencia;
        destino.Tempo = origen.Tempo;
        destino.Genero = origen.Genero;
        return destino;
    }
}

public sealed class CambiarModoDto
{
    public string Modo { get; set; } = string.Empty;
}