using Proyecto.MAUI.Services;

namespace Proyecto.MAUI.Pages;

public partial class LoginPage : ContentPage
{
    private readonly AuthSession _sesion = new();
    private readonly ApiClient _api;

    public LoginPage()
    {
        InitializeComponent();
        _api = new ApiClient(_sesion);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ApiUrl.Text = Preferences.Default.Get("api_url", "https://localhost:7257/");
        MauiProgram.Sesion = _sesion;
    }

    private async void IniciarSesion_Clicked(object? sender, EventArgs e)
    {
        Error.Text = "";
        if (string.IsNullOrWhiteSpace(Usuario.Text) || string.IsNullOrWhiteSpace(Contrasena.Text))
        {
            Error.Text = "Introduce usuario y contraseña.";
            return;
        }

        try
        {
            Preferences.Default.Set("api_url", ApiUrl.Text?.Trim() ?? "https://localhost:7257/");
            var api = new ApiClient(_sesion);
            await api.LoginAsync(Usuario.Text.Trim(), Contrasena.Text);
            MauiProgram.Sesion = _sesion;
            await Shell.Current.GoToAsync("//principal/canciones");
        }
        catch (Exception ex) { Error.Text = $"No se pudo iniciar sesión: {ex.Message}"; }
    }

    private async void Registro_Clicked(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync("//registro");
}
