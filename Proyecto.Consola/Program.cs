using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using Proyecto.Datos.Models;

await new ConsolaApp().EjecutarAsync();

internal sealed class ConsolaApp
{
    private readonly HttpClient _api;
    private string? _token;

    public ConsolaApp()
    {
        string direccion = Environment.GetEnvironmentVariable("PROYECTO_API_URL") ?? "https://localhost:7257/";
        _api = new HttpClient { BaseAddress = new Uri(direccion) };
    }

    public async Task EjecutarAsync()
    {
        while (_token is null)
        {
            Console.Write("Inicia sesion");
            Console.Write("Usuario > ");
            string? usuario = Console.ReadLine();
            Console.Write("Contraseña > ");
            string? contrasena = Console.ReadLine();
            if (usuario is null || contrasena is null) return;

            try
            {
                using HttpResponseMessage response = await _api.PostAsJsonAsync("api/auth/login", new { usuario, contrasena });
                string contenido = await response.Content.ReadAsStringAsync();
                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"No se pudo iniciar sesión: {contenido}");
                    continue;
                }

                LoginResponse? resultado = JsonSerializer.Deserialize<LoginResponse>(contenido, new JsonSerializerOptions(JsonSerializerDefaults.Web));
                _token = resultado?.Token ?? throw new JsonException("La API no devolvió un token JWT.");
                _api.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _token);
            }
            catch (Exception ex) when (ex is HttpRequestException or JsonException or UriFormatException)
            {
                Console.WriteLine($"Error al conectar con la API: {ex.Message}");
                return;
            }
        }

        bool salir = false;
        while (!salir)
        {
            Console.WriteLine("\nSpotifyApp · Gestión musical");
            Console.WriteLine("1. Listar canciones    2. Crear canción    3. Editar canción");
            Console.WriteLine("4. Eliminar canción    5. Importar CSV     6. Cambiar modo");
            Console.WriteLine("7. Migrar DataSet a MySQL    8. Consultar MCP    0. Salir");
            Console.Write("Opción > ");

            try
            {
                switch (Console.ReadLine())
                {
                    case "1": await ListarAsync(); break;
                    case "2": await CrearAsync(); break;
                    case "3": await EditarAsync(); break;
                    case "4": await EliminarAsync(); break;
                    case "5": await ImportarAsync(); break;
                    case "6": await CambiarModoAsync(); break;
                    case "7": await MigrarAsync(); break;
                    case "8": await ConsultarMcpAsync(); break;
                    case "0": salir = true; break;
                    default: Console.WriteLine("Elige una opción del menú."); break;
                }
            }
            catch (Exception ex) when (ex is HttpRequestException or JsonException or IOException or InvalidOperationException or UriFormatException)
            {
                Console.WriteLine($"No se pudo completar la operación: {ex.Message}");
            }
        }
    }

    private async Task ListarAsync()
    {
        List<Cancion>? canciones = await _api.GetFromJsonAsync<List<Cancion>>("api/canciones");
        if (canciones is null || canciones.Count == 0)
        {
            Console.WriteLine("La biblioteca está vacía.");
            return;
        }

        foreach (Cancion cancion in canciones)
            Console.WriteLine($"{cancion.Id}. {cancion.Titulo} — {cancion.Artista} ({cancion.Genero}) · popularidad {cancion.Popularidad}");
    }

    private async Task CrearAsync()
    {
        using HttpResponseMessage response = await _api.PostAsJsonAsync("api/canciones", LeerCancion());
        await AsegurarExitoAsync(response);
        Console.WriteLine("Canción creada.");
    }

    private async Task EditarAsync()
    {
        int id = LeerEntero("ID de la canción");
        Cancion? cancion = await _api.GetFromJsonAsync<Cancion>($"api/canciones/{id}");
        if (cancion is null)
        {
            Console.WriteLine("No se encontró la canción.");
            return;
        }

        Console.Write($"Título [{cancion.Titulo}] > ");
        string? titulo = Console.ReadLine();
        Console.Write($"Artista [{cancion.Artista}] > ");
        string? artista = Console.ReadLine();
        Console.Write($"Género [{cancion.Genero}] > ");
        string? genero = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(titulo)) cancion.Titulo = titulo.Trim();
        if (!string.IsNullOrWhiteSpace(artista)) cancion.Artista = artista.Trim();
        if (!string.IsNullOrWhiteSpace(genero)) cancion.Genero = genero.Trim();
        using HttpResponseMessage response = await _api.PutAsJsonAsync($"api/canciones/{id}", cancion);
        await AsegurarExitoAsync(response);
        Console.WriteLine("Canción actualizada.");
    }

    private async Task EliminarAsync()
    {
        int id = LeerEntero("ID de la canción");
        using HttpResponseMessage response = await _api.DeleteAsync($"api/canciones/{id}");
        await AsegurarExitoAsync(response);
        Console.WriteLine("Canción eliminada.");
    }

    private async Task ImportarAsync()
    {
        Console.Write("Ruta al CSV de Kaggle > ");
        string? ruta = Console.ReadLine()?.Trim().Trim('"');
        if (string.IsNullOrWhiteSpace(ruta) || !File.Exists(ruta))
        {
            Console.WriteLine("No se encontró el fichero indicado.");
            return;
        }

        await using var fichero = File.OpenRead(ruta);
        using var contenido = new MultipartFormDataContent();
        using var archivoCsv = new StreamContent(fichero);
        contenido.Add(archivoCsv, "fichero", Path.GetFileName(ruta));
        using HttpResponseMessage response = await _api.PostAsync("api/persistencia/importar-csv", contenido);
        await AsegurarExitoAsync(response);
        Console.WriteLine(await response.Content.ReadAsStringAsync());
    }

    private async Task CambiarModoAsync()
    {
        ModoResponse? actual = await _api.GetFromJsonAsync<ModoResponse>("api/persistencia/modo");
        string nuevoModo = actual?.Modo == "DataSet" ? "MySql" : "DataSet";
        using HttpResponseMessage response = await _api.PutAsJsonAsync("api/persistencia/modo", new { modo = nuevoModo });
        await AsegurarExitoAsync(response);
        Console.WriteLine($"Modo activo: {nuevoModo}");
    }

    private async Task MigrarAsync()
    {
        using HttpResponseMessage response = await _api.PostAsync("api/persistencia/migrar-a-mysql", null);
        await AsegurarExitoAsync(response);
        Console.WriteLine(await response.Content.ReadAsStringAsync());
    }

    private async Task ConsultarMcpAsync()
    {
        Console.Write("Pregunta sobre tu biblioteca > ");
        string? consulta = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(consulta)) return;
        var transporte = new HttpClientTransport(new HttpClientTransportOptions
        {
            Endpoint = new Uri(_api.BaseAddress!, "/mcp"),
            TransportMode = HttpTransportMode.StreamableHttp
        }, _api);
        await using var cliente = await McpClient.CreateAsync(transporte);
        var resultado = await cliente.CallToolAsync("consultar_canciones",
            new Dictionary<string, object?> { ["consulta"] = consulta });
        if (resultado.IsError == true)
            throw new InvalidOperationException(string.Join(Environment.NewLine, resultado.Content.OfType<TextContentBlock>().Select(bloque => bloque.Text)));
        foreach (TextContentBlock bloque in resultado.Content.OfType<TextContentBlock>())
            Console.WriteLine(bloque.Text);
    }

    private static Cancion LeerCancion()
    {
        Console.Write("Título > ");
        string titulo = Console.ReadLine()?.Trim() ?? string.Empty;
        Console.Write("Artista > ");
        string artista = Console.ReadLine()?.Trim() ?? string.Empty;
        Console.Write("Género > ");
        string genero = Console.ReadLine()?.Trim() ?? string.Empty;
        if (titulo.Length == 0 || artista.Length == 0)
            throw new InvalidOperationException("El título y el artista son obligatorios.");
        return new Cancion { Titulo = titulo, Artista = artista, Genero = genero };
    }

    private static int LeerEntero(string etiqueta)
    {
        Console.Write($"{etiqueta} > ");
        return int.TryParse(Console.ReadLine(), out int valor)
            ? valor
            : throw new InvalidOperationException("Introduce un ID válido.");
    }

    private static async Task AsegurarExitoAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;
        string detalle = await response.Content.ReadAsStringAsync();
        throw new HttpRequestException(string.IsNullOrWhiteSpace(detalle)
            ? $"La API respondió con el estado {(int)response.StatusCode}."
            : detalle, null, response.StatusCode);
    }

    private sealed class LoginResponse { public LoginResponse() { } public string Token { get; set; } = string.Empty; }
    private sealed class ModoResponse { public ModoResponse() { } public string Modo { get; set; } = string.Empty; }
}
