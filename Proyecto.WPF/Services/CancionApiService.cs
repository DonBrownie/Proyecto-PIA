
using Proyecto.Datos.Models;
using System;
using System.Collections.Generic;
using System.IO;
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
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7257/")
            };
        }

        public async Task<List<Cancion>> ObtenerCancionesAsync()
        {
            Autorizar();
            List<Cancion>? canciones = await _httpClient.GetFromJsonAsync<List<Cancion>>("api/canciones");
            return canciones ?? new List<Cancion>();
        }

        public async Task AgregarAsync(Cancion cancion)
        {
            Autorizar();
            using HttpResponseMessage response = await _httpClient.PostAsJsonAsync("api/canciones", cancion);
            await AsegurarExitoAsync(response);
        }

        public async Task ActualizarAsync(Cancion cancion)
        {
            Autorizar();
            using HttpResponseMessage response = await _httpClient.PutAsJsonAsync($"api/canciones/{cancion.Id}", cancion);
            await AsegurarExitoAsync(response);
        }

        public async Task EliminarAsync(int id)
        {
            Autorizar();
            using HttpResponseMessage response = await _httpClient.DeleteAsync($"api/canciones/{id}");
            await AsegurarExitoAsync(response);
        }

        public async Task<string> ObtenerModoAsync()
        {
            Autorizar();
            ModoResponse? respuesta = await _httpClient.GetFromJsonAsync<ModoResponse>("api/persistencia/modo");
            return respuesta?.Modo ?? throw new InvalidOperationException("La API no devolvió el modo de persistencia.");
        }

        public async Task<string> CambiarModoAsync(string modo)
        {
            Autorizar();
            using HttpResponseMessage response = await _httpClient.PutAsJsonAsync("api/persistencia/modo", new { modo });
            await AsegurarExitoAsync(response);
            ModoResponse? resultado = await response.Content.ReadFromJsonAsync<ModoResponse>();
            return resultado?.Modo ?? throw new InvalidOperationException("La API no confirmó el modo de persistencia.");
        }

        public async Task<int> ImportarCsvAsync(string ruta)
        {
            Autorizar();
            await using var fichero = File.OpenRead(ruta);
            using var contenido = new MultipartFormDataContent();
            using var contenidoCsv = new StreamContent(fichero);
            contenido.Add(contenidoCsv, "fichero", Path.GetFileName(ruta));
            using HttpResponseMessage response = await _httpClient.PostAsync("api/persistencia/importar-csv", contenido);
            await AsegurarExitoAsync(response);
            ImportacionResponse? resultado = await response.Content.ReadFromJsonAsync<ImportacionResponse>();
            return resultado?.Importadas ?? throw new InvalidOperationException("La API no devolvió el número de canciones importadas.");
        }

        public async Task<int> MigrarAMySqlAsync()
        {
            Autorizar();
            using HttpResponseMessage response = await _httpClient.PostAsync("api/persistencia/migrar-a-mysql", null);
            await AsegurarExitoAsync(response);
            ImportacionResponse? resultado = await response.Content.ReadFromJsonAsync<ImportacionResponse>();
            return resultado?.Migradas ?? throw new InvalidOperationException("La API no devolvió el número de canciones migradas.");
        }

        private void Autorizar()
        {
            if (string.IsNullOrWhiteSpace(AuthSession.Token))
            {
                throw new InvalidOperationException("Inicia sesión para acceder a la biblioteca.");
            }

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", AuthSession.Token);
        }

        private static async Task AsegurarExitoAsync(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
            {
                return;
            }

            string detalle = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException(
                string.IsNullOrWhiteSpace(detalle)
                    ? $"La API respondió con el estado {(int)response.StatusCode}."
                    : detalle,
                null,
                response.StatusCode);
        }

        private sealed class ModoResponse
        {
            public ModoResponse() { }
            public string Modo { get; set; } = string.Empty;
        }

        private sealed class ImportacionResponse
        {
            public ImportacionResponse() { }
            public int Importadas { get; set; }
            public int Migradas { get; set; }
        }
    }
}
