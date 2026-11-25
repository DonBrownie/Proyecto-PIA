
using Proyecto.Datos.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace Proyecto.WPF.Services
{
    public class CancionApiService
    {
        private readonly HttpClient _httpClient;

        public CancionApiService()
        {
            _httpClient = new HttpClient();

            _httpClient.BaseAddress =
                new Uri("https://localhost:7257/");
        }

        public async Task<List<Cancion>> ObtenerCancionesAsync()
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    AuthSession.Token
                );

            List<Cancion>? canciones =
                await _httpClient.GetFromJsonAsync<List<Cancion>>(
                    "api/canciones"
                );

            return canciones ?? new List<Cancion>();
        }
    }
}
