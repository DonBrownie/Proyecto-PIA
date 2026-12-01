using System.Data;
using Proyecto.Datos.Models;
using Proyecto.Datos.Repositories.Interfaces;

namespace Proyecto.Datos.Repositories;

public sealed class DataSetCancionRepository : ICancionRepository
{
    private readonly DataSet _dataSet = new("BibliotecaMusical");
    private readonly DataTable _canciones;
    private readonly Dictionary<string, DataRow> _filasPorDatasetId = new(StringComparer.Ordinal);
    private readonly Dictionary<int, DataRow> _filasPorMySqlId = new();
    private readonly object _lock = new();

    public DataSetCancionRepository()
    {
        _canciones = new DataTable("Canciones");
        _canciones.Columns.Add(new DataColumn(nameof(Cancion.Id), typeof(int))
        {
            AutoIncrement = true,
            AutoIncrementSeed = 1,
            AutoIncrementStep = 1
        });

        _canciones.Columns.Add(nameof(Cancion.DatasetId), typeof(string));
        _canciones.Columns.Add(nameof(Cancion.MySqlId), typeof(int));
        _canciones.Columns.Add(nameof(Cancion.SpotifyId), typeof(string));
        _canciones.Columns.Add(nameof(Cancion.Artista), typeof(string));
        _canciones.Columns.Add(nameof(Cancion.Titulo), typeof(string));
        _canciones.Columns.Add(nameof(Cancion.AlbumName), typeof(string));
        _canciones.Columns.Add(nameof(Cancion.TimeSignature), typeof(int));
        _canciones.Columns.Add(nameof(Cancion.DuracionMs), typeof(int));
        _canciones.Columns.Add(nameof(Cancion.Explicita), typeof(bool));
        _canciones.Columns.Add(nameof(Cancion.Anio), typeof(int));
        _canciones.Columns.Add(nameof(Cancion.Popularidad), typeof(int));
        _canciones.Columns.Add(nameof(Cancion.Bailabilidad), typeof(double));
        _canciones.Columns.Add(nameof(Cancion.Energia), typeof(double));
        _canciones.Columns.Add(nameof(Cancion.Tonalidad), typeof(int));
        _canciones.Columns.Add(nameof(Cancion.VolumenDb), typeof(double));
        _canciones.Columns.Add(nameof(Cancion.Modo), typeof(int));
        _canciones.Columns.Add(nameof(Cancion.Habla), typeof(double));
        _canciones.Columns.Add(nameof(Cancion.Acustica), typeof(double));
        _canciones.Columns.Add(nameof(Cancion.Instrumentalidad), typeof(double));
        _canciones.Columns.Add(nameof(Cancion.Directo), typeof(double));
        _canciones.Columns.Add(nameof(Cancion.Valencia), typeof(double));
        _canciones.Columns.Add(nameof(Cancion.Tempo), typeof(double));
        _canciones.Columns.Add(nameof(Cancion.Genero), typeof(string));
        _canciones.PrimaryKey = [_canciones.Columns[nameof(Cancion.Id)]!];
        _dataSet.Tables.Add(_canciones);
    }

    public Task<List<Cancion>> ObtenerTodasAsync()
    {
        lock (_lock)
        {
            return Task.FromResult(_canciones.AsEnumerable().Select(Convertir).ToList());
        }
    }

    public Task<Cancion?> ObtenerPorIdAsync(int id)
    {
        lock (_lock)
        {
            DataRow? fila = _canciones.Rows.Find(id);
            return Task.FromResult(fila is null ? null : Convertir(fila));
        }
    }

    public Task AgregarAsync(Cancion cancion)
    {
        lock (_lock)
        {
            cancion.DatasetId ??= Guid.NewGuid().ToString("N");
            DataRow fila = CrearFila(cancion);
            _canciones.Rows.Add(fila);
            cancion.Id = fila.Field<int>(nameof(Cancion.Id));
            RegistrarIndices(cancion, fila);
        }

        return Task.CompletedTask;
    }

    public Task ImportarAsync(IReadOnlyCollection<Cancion> canciones)
    {
        lock (_lock)
        {
            foreach (Cancion cancion in canciones)
            {
                DataRow? existente = cancion.MySqlId is int mySqlId && _filasPorMySqlId.TryGetValue(mySqlId, out DataRow? filaPorMySqlId)
                    ? filaPorMySqlId
                    : !string.IsNullOrWhiteSpace(cancion.DatasetId) && _filasPorDatasetId.TryGetValue(cancion.DatasetId, out DataRow? filaPorDatasetId)
                        ? filaPorDatasetId
                        : null;

                if (existente is not null)
                {
                    ActualizarIndices(cancion, existente);
                    CopiarDatos(cancion, existente);
                    cancion.Id = existente.Field<int>(nameof(Cancion.Id));
                    continue;
                }

                DataRow fila = CrearFila(cancion);
                _canciones.Rows.Add(fila);
                cancion.Id = fila.Field<int>(nameof(Cancion.Id));
                RegistrarIndices(cancion, fila);
            }
        }

        return Task.CompletedTask;
    }

    public Task ActualizarAsync(Cancion cancion)
    {
        lock (_lock)
        {
            DataRow? fila = _canciones.Rows.Find(cancion.Id);
            if (fila is null)
            {
                throw new KeyNotFoundException($"No existe la canción con ID {cancion.Id}.");
            }

            ActualizarIndices(cancion, fila);
            CopiarDatos(cancion, fila);
        }

        return Task.CompletedTask;
    }

    public Task BorrarAsync(Cancion cancion)
    {
        lock (_lock)
        {
            DataRow? fila = _canciones.Rows.Find(cancion.Id);
            if (fila is not null)
            {
                string? datasetId = fila.Field<string?>(nameof(Cancion.DatasetId));
                if (!string.IsNullOrWhiteSpace(datasetId))
                {
                    _filasPorDatasetId.Remove(datasetId);
                }

                int? mySqlId = fila.Field<int?>(nameof(Cancion.MySqlId));
                if (mySqlId is int id)
                {
                    _filasPorMySqlId.Remove(id);
                }

                _canciones.Rows.Remove(fila);
            }
        }

        return Task.CompletedTask;
    }

    private DataRow CrearFila(Cancion cancion)
    {
        DataRow fila = _canciones.NewRow();
        CopiarDatos(cancion, fila);
        return fila;
    }

    private void RegistrarIndices(Cancion cancion, DataRow fila)
    {
        if (!string.IsNullOrWhiteSpace(cancion.DatasetId))
        {
            _filasPorDatasetId[cancion.DatasetId] = fila;
        }

        if (cancion.MySqlId is int mySqlId)
        {
            _filasPorMySqlId[mySqlId] = fila;
        }
    }

    private void ActualizarIndices(Cancion cancion, DataRow fila)
    {
        string? datasetIdAnterior = fila.Field<string?>(nameof(Cancion.DatasetId));
        if (!string.IsNullOrWhiteSpace(datasetIdAnterior) && datasetIdAnterior != cancion.DatasetId)
        {
            _filasPorDatasetId.Remove(datasetIdAnterior);
        }

        int? mySqlIdAnterior = fila.Field<int?>(nameof(Cancion.MySqlId));
        if (mySqlIdAnterior is int idAnterior && mySqlIdAnterior != cancion.MySqlId)
        {
            _filasPorMySqlId.Remove(idAnterior);
        }

        RegistrarIndices(cancion, fila);
    }

    private static void CopiarDatos(Cancion cancion, DataRow fila)
    {
        fila[nameof(Cancion.DatasetId)] = (object?)cancion.DatasetId ?? DBNull.Value;
        fila[nameof(Cancion.MySqlId)] = (object?)cancion.MySqlId ?? DBNull.Value;
        fila[nameof(Cancion.SpotifyId)] = cancion.SpotifyId;
        fila[nameof(Cancion.Artista)] = cancion.Artista;
        fila[nameof(Cancion.Titulo)] = cancion.Titulo;
        fila[nameof(Cancion.AlbumName)] = cancion.AlbumName;
        fila[nameof(Cancion.TimeSignature)] = cancion.TimeSignature;
        fila[nameof(Cancion.DuracionMs)] = cancion.DuracionMs;
        fila[nameof(Cancion.Explicita)] = cancion.Explicita;
        fila[nameof(Cancion.Anio)] = cancion.Anio;
        fila[nameof(Cancion.Popularidad)] = cancion.Popularidad;
        fila[nameof(Cancion.Bailabilidad)] = cancion.Bailabilidad;
        fila[nameof(Cancion.Energia)] = cancion.Energia;
        fila[nameof(Cancion.Tonalidad)] = cancion.Tonalidad;
        fila[nameof(Cancion.VolumenDb)] = cancion.VolumenDb;
        fila[nameof(Cancion.Modo)] = cancion.Modo;
        fila[nameof(Cancion.Habla)] = cancion.Habla;
        fila[nameof(Cancion.Acustica)] = cancion.Acustica;
        fila[nameof(Cancion.Instrumentalidad)] = cancion.Instrumentalidad;
        fila[nameof(Cancion.Directo)] = cancion.Directo;
        fila[nameof(Cancion.Valencia)] = cancion.Valencia;
        fila[nameof(Cancion.Tempo)] = cancion.Tempo;
        fila[nameof(Cancion.Genero)] = cancion.Genero;
    }

    private static Cancion Convertir(DataRow fila)
    {
        return new Cancion
        {
            Id = fila.Field<int>(nameof(Cancion.Id)),
            DatasetId = fila.Field<string?>(nameof(Cancion.DatasetId)),
            MySqlId = fila.Field<int?>(nameof(Cancion.MySqlId)),
            SpotifyId = fila.Field<string>(nameof(Cancion.SpotifyId))!,
            Artista = fila.Field<string>(nameof(Cancion.Artista))!,
            Titulo = fila.Field<string>(nameof(Cancion.Titulo))!,
            AlbumName = fila.Field<string>(nameof(Cancion.AlbumName))!,
            TimeSignature = fila.Field<int>(nameof(Cancion.TimeSignature)),
            DuracionMs = fila.Field<int>(nameof(Cancion.DuracionMs)),
            Explicita = fila.Field<bool>(nameof(Cancion.Explicita)),
            Anio = fila.Field<int>(nameof(Cancion.Anio)),
            Popularidad = fila.Field<int>(nameof(Cancion.Popularidad)),
            Bailabilidad = fila.Field<double>(nameof(Cancion.Bailabilidad)),
            Energia = fila.Field<double>(nameof(Cancion.Energia)),
            Tonalidad = fila.Field<int>(nameof(Cancion.Tonalidad)),
            VolumenDb = fila.Field<double>(nameof(Cancion.VolumenDb)),
            Modo = fila.Field<int>(nameof(Cancion.Modo)),
            Habla = fila.Field<double>(nameof(Cancion.Habla)),
            Acustica = fila.Field<double>(nameof(Cancion.Acustica)),
            Instrumentalidad = fila.Field<double>(nameof(Cancion.Instrumentalidad)),
            Directo = fila.Field<double>(nameof(Cancion.Directo)),
            Valencia = fila.Field<double>(nameof(Cancion.Valencia)),
            Tempo = fila.Field<double>(nameof(Cancion.Tempo)),
            Genero = fila.Field<string>(nameof(Cancion.Genero))!
        };
    }
}
