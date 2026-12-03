using System.Globalization;
using Proyecto.Datos.Models;
using Proyecto.MAUI.Services;

namespace Proyecto.MAUI.Pages;

public partial class DetalleCancionPage : ContentPage
{
    public static Cancion? Editando { get; set; }
    private readonly ApiClient _api;

    public DetalleCancionPage()
    {
        InitializeComponent();
        _api = new ApiClient(MauiProgram.Sesion);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (Editando is Cancion c)
        {
            Title = "Editar canción";
            Titulo.Text = c.Titulo; Artista.Text = c.Artista; Album.Text = c.AlbumName;
            TimeSignature.Text = c.TimeSignature.ToString(CultureInfo.CurrentCulture);
            Genero.Text = c.Genero; Duracion.Text = c.DuracionMs.ToString(CultureInfo.CurrentCulture);
            Anio.Text = c.Anio.ToString(CultureInfo.CurrentCulture); Popularidad.Text = c.Popularidad.ToString(CultureInfo.CurrentCulture);
            Tempo.Text = c.Tempo.ToString(CultureInfo.CurrentCulture); Bailabilidad.Text = c.Bailabilidad.ToString(CultureInfo.CurrentCulture);
            Energia.Text = c.Energia.ToString(CultureInfo.CurrentCulture); Tonalidad.Text = c.Tonalidad.ToString(CultureInfo.CurrentCulture);
            VolumenDb.Text = c.VolumenDb.ToString(CultureInfo.CurrentCulture); Modo.Text = c.Modo.ToString(CultureInfo.CurrentCulture);
            Habla.Text = c.Habla.ToString(CultureInfo.CurrentCulture); Acustica.Text = c.Acustica.ToString(CultureInfo.CurrentCulture);
            Instrumentalidad.Text = c.Instrumentalidad.ToString(CultureInfo.CurrentCulture); Directo.Text = c.Directo.ToString(CultureInfo.CurrentCulture);
            Valencia.Text = c.Valencia.ToString(CultureInfo.CurrentCulture); Explicita.IsChecked = c.Explicita;
        }
        else
        {
            Title = "Nueva canción";
            Titulo.Text = Artista.Text = Album.Text = Genero.Text = string.Empty;
            Duracion.Text = Anio.Text = Popularidad.Text = TimeSignature.Text = Tonalidad.Text = Modo.Text = "0";
            Tempo.Text = Bailabilidad.Text = Energia.Text = VolumenDb.Text = Habla.Text = Acustica.Text = Instrumentalidad.Text = Directo.Text = Valencia.Text = "0";
            Explicita.IsChecked = false;
        }
    }

    private async void Guardar_Clicked(object? sender, EventArgs e)
    {
        Error.Text = "";
        if (string.IsNullOrWhiteSpace(Titulo.Text) || string.IsNullOrWhiteSpace(Artista.Text))
        { Error.Text = "El título y el artista son obligatorios."; return; }

        try
        {
            var c = LeerCancion();
            if (Editando is null) await _api.CrearCancionAsync(c);
            else { c.Id = Editando.Id; await _api.ActualizarCancionAsync(c); }
            Editando = null;
            await Shell.Current.GoToAsync("//principal/canciones");
        }
        catch (Exception ex) { Error.Text = ex.Message; }
    }

    private Cancion LeerCancion() => new()
    {
        Id = Editando?.Id ?? 0, DatasetId = Editando?.DatasetId, MySqlId = Editando?.MySqlId,
        SpotifyId = Editando?.SpotifyId ?? string.Empty,
        Titulo = Titulo.Text.Trim(), Artista = Artista.Text.Trim(), AlbumName = Album.Text?.Trim() ?? "", Genero = Genero.Text?.Trim() ?? "",
        TimeSignature = LeerInt(TimeSignature.Text),
        DuracionMs = LeerInt(Duracion.Text), Anio = LeerInt(Anio.Text), Popularidad = LeerInt(Popularidad.Text),
        Tempo = LeerDouble(Tempo.Text), Bailabilidad = LeerDouble(Bailabilidad.Text), Energia = LeerDouble(Energia.Text),
        Tonalidad = LeerInt(Tonalidad.Text), VolumenDb = LeerDouble(VolumenDb.Text), Modo = LeerInt(Modo.Text),
        Habla = LeerDouble(Habla.Text), Acustica = LeerDouble(Acustica.Text), Instrumentalidad = LeerDouble(Instrumentalidad.Text),
        Directo = LeerDouble(Directo.Text), Valencia = LeerDouble(Valencia.Text), Explicita = Explicita.IsChecked
    };

    private static int LeerInt(string? texto) => int.TryParse(texto, NumberStyles.Integer, CultureInfo.CurrentCulture, out int v) ? v : throw new InvalidOperationException("Introduce valores enteros válidos.");
    private static double LeerDouble(string? texto) => double.TryParse(texto, NumberStyles.Float, CultureInfo.CurrentCulture, out double v) ? v : throw new InvalidOperationException("Introduce valores numéricos válidos.");

    private async void Cancelar_Clicked(object? sender, EventArgs e)
    {
        Editando = null;
        await Shell.Current.GoToAsync("//principal/canciones");
    }
}
