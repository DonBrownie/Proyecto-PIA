using Proyecto.WPF.Model;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Windows;

namespace Proyecto.WPF.Services
{
    public class AuthApiService
    {
        private readonly HttpClient _httpClient;

        public AuthApiService()
        {
            _httpClient = new HttpClient();

            _httpClient.BaseAddress = new Uri("https://localhost:7257/");
        }

        public async Task<RegistroResponeModel?> RegistrarAsync(RegistroModel registro)
        {
            HttpResponseMessage message = await _httpClient.PostAsJsonAsync(
                "api/auth/registro", registro);

            string contenido = await message.Content.ReadAsStringAsync();

            MessageBox.Show(contenido);

            return await message.Content.ReadFromJsonAsync<RegistroResponeModel>();
        }

        public async Task<LoginResponseModel> LoginAsync(LoginModel login)
        {
            HttpResponseMessage message = await _httpClient.PostAsJsonAsync("api/auth/login", login);

            string contenido = await message.Content.ReadAsStringAsync();

            MessageBox.Show(contenido);

            return await message.Content.ReadFromJsonAsync<LoginResponseModel>();
        }

    }
}
