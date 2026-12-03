using System.Net.Http.Headers;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

namespace Proyecto.MAUI.Services;

public sealed class McpChatService
{
    private readonly AuthSession _sesion;
    public McpChatService(AuthSession sesion) => _sesion = sesion;

    public async Task<string> ConsultarAsync(string consulta)
    {
        if (string.IsNullOrWhiteSpace(_sesion.Token))
            throw new InvalidOperationException("Inicia sesión antes de consultar el asistente.");

        using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(90) };
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _sesion.Token);
        string baseUrl = Preferences.Default.Get("api_url", "https://localhost:7257/");
        var transporte = new HttpClientTransport(new HttpClientTransportOptions
        {
            Endpoint = new Uri(new Uri(baseUrl), "mcp"),
            TransportMode = HttpTransportMode.StreamableHttp
        }, http);

        await using var cliente = await McpClient.CreateAsync(transporte);
        var resultado = await cliente.CallToolAsync("consultar_canciones",
            new Dictionary<string, object?> { ["consulta"] = consulta });

        if (resultado.IsError == true)
            throw new InvalidOperationException(string.Join(Environment.NewLine,
                resultado.Content.OfType<TextContentBlock>().Select(b => b.Text)));

        string respuesta = string.Join(Environment.NewLine,
            resultado.Content.OfType<TextContentBlock>().Select(b => b.Text));
        return string.IsNullOrWhiteSpace(respuesta) ? "El servidor MCP devolvió una respuesta vacía." : respuesta;
    }
}
