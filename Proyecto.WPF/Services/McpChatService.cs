using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

namespace Proyecto.WPF.Services;

public sealed class McpChatService
{
    public async Task<string> ConsultarAsync(string consulta, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(AuthSession.Token))
        {
            throw new InvalidOperationException("Inicia sesión antes de consultar el asistente.");
        }

        using var httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(90) };
        httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", AuthSession.Token);
        var transporte = new HttpClientTransport(new HttpClientTransportOptions
        {
            Endpoint = new Uri("https://localhost:7257/mcp"),
            TransportMode = HttpTransportMode.StreamableHttp
        }, httpClient);

        await using var cliente = await McpClient.CreateAsync(transporte, cancellationToken: cancellationToken);
        var resultado = await cliente.CallToolAsync(
            "consultar_canciones",
            new Dictionary<string, object?> { ["consulta"] = consulta },
            cancellationToken: cancellationToken);

        if (resultado.IsError == true)
        {
            throw new InvalidOperationException(string.Join(Environment.NewLine,
                resultado.Content.OfType<TextContentBlock>().Select(bloque => bloque.Text)));
        }

        string respuesta = string.Join(Environment.NewLine,
            resultado.Content.OfType<TextContentBlock>().Select(bloque => bloque.Text));
        return string.IsNullOrWhiteSpace(respuesta)
            ? throw new InvalidOperationException("El servidor MCP devolvió una respuesta vacía.")
            : respuesta;
    }
}
