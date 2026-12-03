
using Microsoft.EntityFrameworkCore;
using Proyecto.Datos.Data;
using Proyecto.Datos.Models;
using Proyecto.Datos.Repositories.Interfaces;

namespace Proyecto.Datos.Repositories;

public class MySqlCancionRepository : ICancionRepository
{
    private readonly AppDbContext _context;

    public MySqlCancionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Cancion>> ObtenerTodasAsync()
    {
        return await _context.Canciones.ToListAsync();
    }

    public async Task<Cancion?> ObtenerPorIdAsync(int id)
    {
        return await _context.Canciones.FindAsync(id);
    }

    public async Task AgregarAsync(Cancion cancion)
    {
        _context.Canciones.Add(cancion);
        await _context.SaveChangesAsync();
    }


    public async Task ImportarAsync(IReadOnlyCollection<Cancion> canciones)
    {
        const int tamanoLote = 500;

        int totalProcesadas = 0;

        foreach (Cancion[] bloque in canciones.Chunk(tamanoLote))
        {
            // Comprobar que todas las canciones tienen identificador
            if (bloque.Any(c => string.IsNullOrWhiteSpace(c.DatasetId)))
            {
                throw new InvalidOperationException(
                    "Hay canciones sin DatasetId. Revisa el CSV.");
            }

            // Evitar duplicados dentro del mismo bloque
            List<Cancion> lote = bloque
                .GroupBy(c => c.DatasetId!, StringComparer.Ordinal)
                .Select(g => g.First())
                .ToList();

            List<string> ids = lote
                .Select(c => c.DatasetId!)
                .ToList();

            // Buscar las canciones que ya existen en MySQL
            List<Cancion> encontrados = await _context.Canciones
                .Where(c => c.DatasetId != null &&
                            ids.Contains(c.DatasetId))
                .ToListAsync();

            var existentes = encontrados.ToDictionary(
                c => c.DatasetId!,
                StringComparer.Ordinal);

            // Insertar las nuevas o actualizar las existentes
            foreach (Cancion cancion in lote)
            {
                if (existentes.TryGetValue(
                    cancion.DatasetId!,
                    out Cancion? existente))
                {
                    Copiar(cancion, existente);
                }
                else
                {
                    _context.Canciones.Add(cancion);
                }
            }

            // Guardar solamente este bloque
            await _context.SaveChangesAsync();

            totalProcesadas += lote.Count;

            // Liberar las entidades seguidas por EF
            _context.ChangeTracker.Clear();

            Console.WriteLine(
                $"Importadas {totalProcesadas}/{canciones.Count} canciones");
        }
    }


    private static void Copiar(Cancion origen, Cancion destino)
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
    }

    public async Task ActualizarAsync(Cancion cancion)
    {
        await _context.SaveChangesAsync();
    }

    public async Task BorrarAsync(Cancion cancion)
    {
        _context.Canciones.Remove(cancion);
        await _context.SaveChangesAsync();
    }
}
