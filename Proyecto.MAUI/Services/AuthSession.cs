namespace Proyecto.MAUI.Services;

public sealed class AuthSession
{
    public string? Token { get; private set; }
    public string Usuario { get; private set; } = string.Empty;

    public void Iniciar(string token, string usuario)
    {
        Token = token;
        Usuario = usuario;
    }

    public void Cerrar() { Token = null; Usuario = string.Empty; }
}
