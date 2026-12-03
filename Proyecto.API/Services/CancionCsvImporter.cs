using System.Globalization;
using System.Text;
using Proyecto.Datos.Models;

namespace Proyecto.API.Services;

public sealed class CancionCsvImporter
{
    public async Task<List<Cancion>> LeerAsync(Stream stream, CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, bufferSize: 1024, leaveOpen: true);
        string? lineaCabecera = await reader.ReadLineAsync(cancellationToken);
        if (string.IsNullOrWhiteSpace(lineaCabecera))
        {
            throw new InvalidDataException("El fichero CSV está vacío.");
        }

        List<string> cabeceras = ParsearLinea(lineaCabecera)
            .Select(Normalizar)
            .ToList();
        int indiceTitulo = BuscarColumna(cabeceras, "titulo", "title", "trackname", "name");
        int indiceArtista = BuscarColumna(cabeceras, "artista", "artist", "artists");
        int indiceDatasetId = BuscarColumna(
        cabeceras, "datasetid", "rowid", "index", "");

       if (indiceDatasetId < 0 && cabeceras.Count > 0
            && cabeceras[0] == "")
        {
            indiceDatasetId = 0;
        }
        if (indiceTitulo < 0 || indiceArtista < 0)
        {
            throw new InvalidDataException("El CSV debe incluir columnas de título (track_name) y artista (artists). Comprueba que sea un dataset de canciones.");
        }

        var canciones = new List<Cancion>();
        while (await reader.ReadLineAsync(cancellationToken) is { } linea)
        {
            if (string.IsNullOrWhiteSpace(linea))
            {
                continue;
            }

            List<string> valores = ParsearLinea(linea);
            string titulo = Obtener(valores, indiceTitulo).Trim();
            string artista = Obtener(valores, indiceArtista).Trim();
            if (titulo.Length == 0 || artista.Length == 0)
            {
                continue;
            }

            string? datasetId = Obtener(valores, indiceDatasetId).Trim();

            string spotifyId = ObtenerColumna(valores, cabeceras, "trackid", "spotifyid");

            if (string.IsNullOrWhiteSpace(datasetId))
            {
                throw new InvalidDataException(
                    "Una fila del CSV no tiene DatasetId, comprueba la primera columna del fichero.");
            }
            if (string.IsNullOrWhiteSpace(datasetId))
            {
                datasetId = string.IsNullOrWhiteSpace(spotifyId) ? null : spotifyId;
            }

            canciones.Add(new Cancion
            {
                DatasetId = datasetId,
                SpotifyId = spotifyId,
                Titulo = titulo,
                Artista = artista,
                AlbumName = ObtenerColumna(valores, cabeceras, "albumname", "album"),
                TimeSignature = LeerInt(valores, cabeceras, "timesignature", "time_signature"),
                Genero = ObtenerColumna(valores, cabeceras, "trackgenre", "genre", "genero"),
                Popularidad = LeerInt(valores, cabeceras, "popularity", "popularidad"),
                DuracionMs = LeerInt(valores, cabeceras, "durationms", "duration_ms", "duracionms"),
                Explicita = LeerBool(valores, cabeceras, "explicit", "explicita"),
                Anio = LeerAnio(valores, cabeceras),
                Bailabilidad = LeerDouble(valores, cabeceras, "danceability", "bailabilidad"),
                Energia = LeerDouble(valores, cabeceras, "energy", "energia"),
                Tonalidad = LeerInt(valores, cabeceras, "key", "tonalidad"),
                VolumenDb = LeerDouble(valores, cabeceras, "loudness", "volumedb"),
                Modo = LeerInt(valores, cabeceras, "mode", "modo"),
                Habla = LeerDouble(valores, cabeceras, "speechiness", "habla"),
                Acustica = LeerDouble(valores, cabeceras, "acousticness", "acustica"),
                Instrumentalidad = LeerDouble(valores, cabeceras, "instrumentalness", "instrumentalidad"),
                Directo = LeerDouble(valores, cabeceras, "liveness", "directo"),
                Valencia = LeerDouble(valores, cabeceras, "valence", "valencia"),
                Tempo = LeerDouble(valores, cabeceras, "tempo")
            });
        }

        if (canciones.Count == 0)
        {
            throw new InvalidDataException("El CSV no contiene canciones válidas.");
        }

        return canciones;
    }

    private static string Normalizar(string valor)
    {
        return new string(valor.Trim().TrimStart('\uFEFF')
            .Where(char.IsLetterOrDigit)
            .Select(char.ToLowerInvariant)
            .ToArray());
    }

    private static int BuscarColumna(IReadOnlyList<string> cabeceras, params string[] nombres)
    {
        for (int indice = 0; indice < cabeceras.Count; indice++)
        {
            if (nombres.Contains(cabeceras[indice], StringComparer.OrdinalIgnoreCase))
            {
                return indice;
            }
        }

        return -1;
    }

    private static string ObtenerColumna(List<string> valores, IReadOnlyList<string> cabeceras, params string[] nombres)
    {
        return Obtener(valores, BuscarColumna(cabeceras, nombres));
    }

    private static int LeerInt(List<string> valores, IReadOnlyList<string> cabeceras, params string[] nombres)
    {
        return int.TryParse(ObtenerColumna(valores, cabeceras, nombres), NumberStyles.Integer, CultureInfo.InvariantCulture, out int resultado)
            ? resultado
            : 0;
    }

    private static double LeerDouble(List<string> valores, IReadOnlyList<string> cabeceras, params string[] nombres)
    {
        return double.TryParse(ObtenerColumna(valores, cabeceras, nombres), NumberStyles.Float, CultureInfo.InvariantCulture, out double resultado)
            ? resultado
            : 0;
    }

    private static int LeerAnio(List<string> valores, IReadOnlyList<string> cabeceras)
    {
        int anio = LeerInt(valores, cabeceras, "year", "anio");
        if (anio != 0)
        {
            return anio;
        }

        string fecha = ObtenerColumna(valores, cabeceras, "releasedate", "release_date");
        return fecha.Length >= 4 && int.TryParse(fecha.AsSpan(0, 4), out anio) ? anio : 0;
    }

    private static bool LeerBool(List<string> valores, IReadOnlyList<string> cabeceras, params string[] nombres)
    {
        string valor = ObtenerColumna(valores, cabeceras, nombres);
        return valor == "1" || bool.TryParse(valor, out bool resultado) && resultado;
    }

    private static string Obtener(IReadOnlyList<string> valores, int indice)
    {
        return indice >= 0 && indice < valores.Count ? valores[indice] : string.Empty;
    }

    private static List<string> ParsearLinea(string linea)
    {
        var campos = new List<string>();
        var campo = new StringBuilder();
        bool entreComillas = false;

        for (int indice = 0; indice < linea.Length; indice++)
        {
            char caracter = linea[indice];
            if (caracter == '"')
            {
                if (entreComillas && indice + 1 < linea.Length && linea[indice + 1] == '"')
                {
                    campo.Append('"');
                    indice++;
                }
                else
                {
                    entreComillas = !entreComillas;
                }
            }
            else if (caracter == ',' && !entreComillas)
            {
                campos.Add(campo.ToString());
                campo.Clear();
            }
            else
            {
                campo.Append(caracter);
            }
        }

        campos.Add(campo.ToString());
        return campos;
    }
}
