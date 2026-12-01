using Proyecto.MAUI.Services;

namespace Proyecto.MAUI.Pages;

public partial class ChatPage : ContentPage
{
    private readonly McpChatService _chat;

    public ChatPage()
    {
        InitializeComponent();
        _chat = new McpChatService(MauiProgram.Sesion);
    }

    private async void Enviar_Clicked(object? sender, EventArgs e)
    {
        string pregunta = Consulta.Text?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(pregunta)) return;

        Agregar(pregunta, true);
        Consulta.Text = "";
        Enviar.IsEnabled = false;
        try
        {
            Agregar(await _chat.ConsultarAsync(pregunta), false);
        }
        catch (Exception ex)
        {
            Agregar($"No se pudo completar la consulta MCP: {ex.Message}", false);
        }
        finally { Enviar.IsEnabled = true; }
    }

    private void Agregar(string texto, bool usuario)
    {
        Mensajes.Add(new Border
        {
            Padding = 12,
            HorizontalOptions = usuario ? LayoutOptions.End : LayoutOptions.Start,
            MaximumWidthRequest = 600,
            BackgroundColor = usuario ? Color.FromArgb("#292929") : Color.FromArgb("#284130"),
            Content = new Label { Text = texto, TextColor = Colors.White }
        });
    }
}
