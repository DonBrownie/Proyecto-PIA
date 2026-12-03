using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace Proyecto.MAUI.Services;

public sealed class ApiClient
{
    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(90) };
    private readonly AuthSession _sesion;

    public ApiClient(AuthSession sesion)
    {
        _sesion = sesion;
        string baseUrl = Preferences.Default.Get("api_url", "https://localhost:7257/");
        _http.BaseAddress = new Uri(baseUrl);
    }

    public async Task RegistrarAsync(string usuario, string email, string contrasena)
    {
        using var response = await _http.PostAsJsonAsync("api/auth/registro", new { usuario, email, contrasena });
        await AsegurarExitoAsync(response);
    }

    public async Task<(string Token, string Usuario)> LoginAsync(string usuario, string contrasena)
    {
        using var response = await _http.PostAsJsonAsync("api/auth/login", new { usuario, contrasena });
        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException(await response.Content.ReadAsStringAsync(), null, response.StatusCode);

        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        string token = json.RootElement.GetProperty("token").GetString()!;
        string nombre = json.RootElement.TryGetProperty("usuario", out var u) ? u.GetString() ?? usuario : usuario;
        _sesion.Iniciar(token, nombre);
        return (token, nombre);
    }

    private void Autorizar() => _http.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue("Bearer", _sesion.Token ?? throw new InvalidOperationException("Inicia sesión para continuar."));

    public async Task<List<Proyecto.Datos.Models.Cancion>> ObtenerCancionesAsync()
    {
        Autorizar();
        return await _http.GetFromJsonAsync<List<Proyecto.Datos.Models.Cancion>>("api/canciones") ?? [];
    }

    public async Task CrearCancionAsync(Proyecto.Datos.Models.Cancion c)
    {
        Autorizar();
        using var response = await _http.PostAsJsonAsync("api/canciones", c);
        await AsegurarExitoAsync(response);
    }

    public async Task ActualizarCancionAsync(Proyecto.Datos.Models.Cancion c)
    {
        Autorizar();
        using var response = await _http.PutAsJsonAsync($"api/canciones/{c.Id}", c);
        await AsegurarExitoAsync(response);
    }

    public async Task EliminarCancionAsync(int id)
    {
        Autorizar();
        using var response = await _http.DeleteAsync($"api/canciones/{id}");
        await AsegurarExitoAsync(response);
    }

    private static async Task AsegurarExitoAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;
        string detalle = await response.Content.ReadAsStringAsync();
        throw new HttpRequestException(string.IsNullOrWhiteSpace(detalle)
            ? $"La API respondió con el estado {(int)response.StatusCode}." : detalle,
            null, response.StatusCode);
    }
}
