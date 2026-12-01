using Proyecto.MAUI.Services;

namespace Proyecto.MAUI.Pages;

public partial class RegistroPage : ContentPage
{
    public RegistroPage() => InitializeComponent();

    private async void Registrar_Clicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(Usuario.Text) || string.IsNullOrWhiteSpace(Email.Text) || string.IsNullOrWhiteSpace(Contrasena.Text))
        {
            Mensaje.Text = "Completa todos los campos.";
            return;
        }
        try
        {
            await new ApiClient(MauiProgram.Sesion).RegistrarAsync(Usuario.Text.Trim(), Email.Text.Trim(), Contrasena.Text);
            Mensaje.TextColor = Colors.Green;
            Mensaje.Text = "Cuenta creada. Ya puedes iniciar sesión.";
        }
        catch (Exception ex) { Mensaje.Text = ex.Message; Mensaje.TextColor = Colors.Red; }
    }

    private async void Volver_Clicked(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync("//login");
}
