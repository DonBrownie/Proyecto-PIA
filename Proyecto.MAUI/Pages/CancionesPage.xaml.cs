using Proyecto.Datos.Models;
using Proyecto.MAUI.Services;

namespace Proyecto.MAUI.Pages;

public partial class CancionesPage : ContentPage
{
    private readonly ApiClient _api;
    private List<Cancion> _todas = [];

    public CancionesPage()
    {
        InitializeComponent();
        _api = new ApiClient(MauiProgram.Sesion);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CargarAsync();
    }

    private async Task CargarAsync()
    {
        try
        {
            _todas = await _api.ObtenerCancionesAsync();
            Filtrar(Buscar.Text);
        }
        catch (Exception ex) { await DisplayAlertAsync("Error", ex.Message, "Aceptar"); }
    }

    private void Filtrar(string? texto)
    {
        string filtro = texto?.Trim() ?? "";
        Lista.ItemsSource = string.IsNullOrWhiteSpace(filtro)
            ? _todas
            : _todas.Where(c => c.Titulo.Contains(filtro, StringComparison.CurrentCultureIgnoreCase)
                || c.Artista.Contains(filtro, StringComparison.CurrentCultureIgnoreCase)).ToList();
    }

    private void Buscar_TextChanged(object? sender, TextChangedEventArgs e) => Filtrar(e.NewTextValue);
    private async void Actualizar_Clicked(object? sender, EventArgs e) => await CargarAsync();

    private async void Refrescar_Refreshing(object? sender, EventArgs e)
    {
        await CargarAsync();
        Refrescar.IsRefreshing = false;
    }

    private async void Nueva_Clicked(object? sender, EventArgs e)
    {
        DetalleCancionPage.Editando = null;
        await Shell.Current.GoToAsync("detalle");
    }

    private async void Lista_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Cancion cancion)
        {
            Lista.SelectedItem = null;
            DetalleCancionPage.Editando = cancion;
            await Shell.Current.GoToAsync("detalle");
        }
    }

    private async void Eliminar_Clicked(object? sender, EventArgs e)
    {
        if ((sender as Button)?.CommandParameter is not Cancion cancion) return;
        bool confirmar = await DisplayAlertAsync("Eliminar canción", $"¿Eliminar «{cancion.Titulo}" + "»?", "Eliminar", "Cancelar");
        if (!confirmar) return;
        try
        {
            await _api.EliminarCancionAsync(cancion.Id);
            await CargarAsync();
        }
        catch (Exception ex) { await DisplayAlertAsync("Error", ex.Message, "Aceptar"); }
    }
}
