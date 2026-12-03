
using System;
using System.ComponentModel;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
using Proyecto.WPF.Model;
using Proyecto.WPF.Services;

namespace Proyecto.WPF.ViewModel
{
    public class RegistroViewModel : INotifyPropertyChanged
    {
        private readonly AuthApiService _authService;

        private string _usuario = "";
        private string _email = "";
        private string _contrasena = "";
        private string _mensaje = "";

        public string Mensaje
        {
            get { return _mensaje; }
            set
            {
                _mensaje = value;
                OnPropertyChanged(nameof(Mensaje));

            }
        }
        public string Usuario
        {
            get => _usuario;
            set
            {
                _usuario = value;
                OnPropertyChanged(nameof(Usuario));
            }
        }

        public string Email
        {
            get => _email;
            set
            {
                _email = value;
                OnPropertyChanged(nameof(Email));
            }
        }

        public string Contrasena
        {
            get => _contrasena;
            set
            {
                _contrasena = value;
                OnPropertyChanged(nameof(Contrasena));
            }
        }

        public RelayCommand RegistroCommand { get; }

        public RegistroViewModel()
        {
            _authService = new AuthApiService();

            RegistroCommand = new RelayCommand(Registrar);
        }

        private async void Registrar()
        {
            if (string.IsNullOrWhiteSpace(Usuario) ||
                string.IsNullOrWhiteSpace(Email) ||
                string.IsNullOrWhiteSpace(Contrasena))
            {
                Mensaje = "Rellena todos los campos.";
                return;
            }

            if (Usuario.Trim().Length < 3)
            {
                Mensaje = "El nombre es mu corto";
                return;
            }

            RegistroModel registro = new RegistroModel
            {
                Usuario = Usuario,
                Email = Email,
                Contrasena = Contrasena
            };

                try
                {
                    RegistroResponeModel? resultado = await _authService.RegistrarAsync(registro);
                    Mensaje = resultado?.Mensaje ?? "La API no devolvió el resultado del registro.";

                    if (resultado?.Id is not null)
                    {
                        Usuario = "";
                        Email = "";
                        Contrasena = "";
                    }
                }
                catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
                {
                    Mensaje = $"No se pudo completar el registro: {ex.Message}";
                }
        }
        

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propiedad)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propiedad));
        }
    }
}
