namespace Proyecto.Datos.Models;

public class Cancion
{
    public int Id { get; set; }

    public string? DatasetId { get; set; }
    public int? MySqlId { get; set; }
    public string SpotifyId { get; set; } = "";
    public string Artista { get; set; } = "";
    public string Titulo { get; set; } = "";
    public string AlbumName { get; set; } = "";
    public int TimeSignature { get; set; }
    public int DuracionMs { get; set; }
    public bool Explicita { get; set; }
    public int Anio { get; set; }
    public int Popularidad { get; set; }

    public double Bailabilidad { get; set; }
    public double Energia { get; set; }
    public int Tonalidad { get; set; }
    public double VolumenDb { get; set; }
    public int Modo { get; set; }
    public double Habla { get; set; }
    public double Acustica { get; set; }
    public double Instrumentalidad { get; set; }
    public double Directo { get; set; }
    public double Valencia { get; set; }
    public double Tempo { get; set; }

    public string Genero { get; set; } = "";
}