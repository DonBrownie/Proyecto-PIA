using System.ComponentModel;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using ModelContextProtocol.Server;
using Proyecto.Datos.Data;
using Proyecto.Datos.Models;
using Proyecto.Datos.Repositories.Interfaces;

namespace Proyecto.API.Services;

[McpServerToolType]
public sealed class McpCancionesTools(
    IServiceScopeFactory scopeFactory,
    IHttpClientFactory httpClientFactory,
    IOptions<PersistenceOptions> persistenceOptions)
{
    [McpServerTool(Name = "consultar_canciones")]
    [Description("Responde en español a preguntas sobre las canciones, artistas, géneros y popularidad de la biblioteca musical.")]
    public async Task<string> ConsultarCanciones(
        [Description("Pregunta en lenguaje natural sobre la biblioteca musical.")] string consulta,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(consulta))
        {
            return "Escribe una pregunta sobre la biblioteca musical.";
        }

        await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
        ICancionRepository repositorio = scope.ServiceProvider.GetRequiredService<ICancionRepository>();
        List<Cancion> canciones = await repositorio.ObtenerTodasAsync();
        string? respuesta = ResolverConReglas(consulta, canciones);
        if (respuesta is not null)
        {
            return respuesta;
        }

        if (!string.Equals(persistenceOptions.Value.Router, "Llm", StringComparison.OrdinalIgnoreCase))
        {
            return "No he encontrado canciones que coincidan. Prueba con un artista, título o género.";
        }

        return await ConsultarLlmAsync(consulta, canciones, cancellationToken);
    }

    private static string? ResolverConReglas(string consulta, List<Cancion> canciones)
    {
        string texto = Normalizar(consulta);
        if (ContieneAlguna(texto, "cuantas canciones", "cuantos temas", "numero de canciones", "total de canciones", "cuantas hay"))
        {
            return $"La biblioteca contiene {canciones.Count} canciones.";
        }

        if (ContieneAlguna(texto, "mas populares", "mas popular", "populares", "mayor popularidad"))
        {
            List<Cancion> populares = canciones.OrderByDescending(c => c.Popularidad).Take(10).ToList();
            return populares.Count == 0
                ? "La biblioteca todavía no contiene canciones."
                : "Las canciones más populares son:\n" + Formatear(populares);
        }

        string? genero = canciones
            .Select(c => c.Genero)
            .Where(g => !string.IsNullOrWhiteSpace(g))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault(g => texto.Contains(Normalizar(g), StringComparison.Ordinal));
        if (genero is not null)
        {
            List<Cancion> delGenero = canciones
                .Where(c => string.Equals(c.Genero, genero, StringComparison.OrdinalIgnoreCase))
                .Take(20)
                .ToList();
            return delGenero.Count == 0
                ? $"No hay canciones del género {genero}."
                : $"Canciones de {genero}:\n" + Formatear(delGenero);
        }

        if (ContieneAlguna(texto, "lista canciones", "listar canciones", "todas las canciones", "mi biblioteca", "que canciones hay"))
        {
            return canciones.Count == 0
                ? "La biblioteca todavía no contiene canciones."
                : $"Canciones de la biblioteca ({canciones.Count}):\n" + Formatear(canciones.Take(20));
        }

        string[] palabras = texto.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Where(p => p.Length > 2 && !PalabrasIgnoradas.Contains(p))
            .ToArray();
        if (palabras.Length == 0)
        {
            return null;
        }

        List<Cancion> coincidencias = canciones
            .Where(c => palabras.Any(p => Normalizar(c.Titulo).Contains(p, StringComparison.Ordinal) ||
                                         Normalizar(c.Artista).Contains(p, StringComparison.Ordinal)))
            .Take(20)
            .ToList();
        return coincidencias.Count == 0
            ? null
            : "He encontrado estas canciones:\n" + Formatear(coincidencias);
    }

    private async Task<string> ConsultarLlmAsync(string consulta, List<Cancion> canciones, CancellationToken cancellationToken)
    {
        string url = Environment.GetEnvironmentVariable("LLM_API_URL") ?? "http://127.0.0.1:1234/v1/chat/completions";
        string modelo = Environment.GetEnvironmentVariable("LLM_MODEL") ?? "qwen/qwen3-4b-2507";
        string? clave = Environment.GetEnvironmentVariable("LLM_API_KEY");
        var http = httpClientFactory.CreateClient("llm");
        if (!string.IsNullOrWhiteSpace(clave))
        {
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", clave);
        }

        string datos = string.Join(Environment.NewLine, canciones.Take(100).Select(c =>
            $"{c.Titulo} — {c.Artista} — {c.Genero} — popularidad {c.Popularidad}"));
        var solicitud = new
        {
            model = modelo,
            stream = false,
            messages = new[]
            {
                new { role = "system", content = "Responde en español y utiliza únicamente los datos de canciones proporcionados. Si los datos no bastan, dilo." },
                new { role = "user", content = $"Datos de la biblioteca:\n{datos}\n\nPregunta: {consulta}" }
            }
        };

        using HttpResponseMessage response = await http.PostAsJsonAsync(url, solicitud, cancellationToken);
        response.EnsureSuccessStatusCode();
        RespuestaLlm? resultado = await response.Content.ReadFromJsonAsync<RespuestaLlm>(cancellationToken);
        return resultado?.Choices?.FirstOrDefault()?.Message?.Content
            ?? throw new JsonException("El modelo no devolvió una respuesta de texto.");
    }

    private static string Formatear(IEnumerable<Cancion> canciones)
    {
        return string.Join(Environment.NewLine, canciones.Select(c =>
            $"• {c.Titulo} — {c.Artista} ({c.Genero}, popularidad {c.Popularidad})"));
    }

    private static bool ContieneAlguna(string texto, params string[] patrones)
    {
        return patrones.Any(p => texto.Contains(p, StringComparison.Ordinal));
    }

    private static string Normalizar(string texto)
    {
        string descompuesto = texto.ToLowerInvariant().Normalize(System.Text.NormalizationForm.FormD);
        return string.Concat(descompuesto
            .Where(c => System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark))
            .Normalize(System.Text.NormalizationForm.FormC);
    }

    private static readonly HashSet<string> PalabrasIgnoradas = new(StringComparer.Ordinal)
    {
        "que", "quien", "cual", "cuales", "dime", "muestra", "busca", "buscar", "cancion", "canciones",
        "tema", "temas", "hay", "tiene", "tienen", "sobre", "para", "del", "las", "los", "una", "uno",
        "con", "por", "favor", "quiero", "me", "gustaria", "artista", "genero", "popular"
    };

    private sealed record RespuestaLlm(OpcionLlm[]? Choices);
    private sealed record OpcionLlm(MensajeLlm? Message);
    private sealed record MensajeLlm([property: JsonPropertyName("content")] string? Content);
}
