using Proyecto.WPF.Model;
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace Proyecto.WPF.Services
{
    public class AuthApiService
    {
        private readonly HttpClient _httpClient;

        public AuthApiService()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7257/")
            };
        }

        public async Task<RegistroResponeModel?> RegistrarAsync(RegistroModel registro)
        {
            using HttpResponseMessage response = await _httpClient.PostAsJsonAsync("api/auth/registro", registro);
            string contenido = await response.Content.ReadAsStringAsync();
            RegistroResponeModel? resultado = JsonSerializer.Deserialize<RegistroResponeModel>(contenido, new JsonSerializerOptions(JsonSerializerDefaults.Web));
            if (resultado is null)
            {
                throw new JsonException("La API no devolvió el resultado del registro.");
            }

            return resultado;
        }

        public async Task<LoginResponseModel> LoginAsync(LoginModel login)
        {
            using HttpResponseMessage response = await _httpClient.PostAsJsonAsync("api/auth/login", login);
            string contenido = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(LeerMensaje(contenido), null, response.StatusCode);
            }

            return JsonSerializer.Deserialize<LoginResponseModel>(contenido, new JsonSerializerOptions(JsonSerializerDefaults.Web))
                ?? throw new JsonException("La API no devolvió los datos de inicio de sesión.");
        }

        private static string LeerMensaje(string contenido)
        {
            try
            {
                using JsonDocument documento = JsonDocument.Parse(contenido);
                if (documento.RootElement.TryGetProperty("mensaje", out JsonElement mensaje))
                {
                    return mensaje.GetString() ?? "No se pudo completar la autenticación.";
                }
            }
            catch (JsonException)
            {
            }

            return "No se pudo completar la autenticación. Comprueba los datos e inténtalo de nuevo.";
        }
    }
}
