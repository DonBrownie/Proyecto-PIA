
using Proyecto.WPF.Model;
using Proyecto.WPF.Services;
using System.ComponentModel;
using System.Net.Http;
using System.Text.Json;
using System.Windows.Input;

namespace Proyecto.WPF.ViewModel
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        public LoginModel Login { get; set; }
        private readonly AuthApiService _authService;
        private string _mensaje = "";

        public event Action? LoginCorrecto;

        public string Mensaje
        {
            get { return _mensaje; }
            set
            {
                _mensaje = value;
                OnPropertyChanged(nameof(Mensaje));
            }
        }

        public ICommand LoginCommand { get; private set; }

        public LoginViewModel()
        {
            Login = new LoginModel();
            LoginCommand = new RelayCommand(IniciarSesion);
            _authService = new AuthApiService();
        }

        private async void IniciarSesion()
        {
            if (string.IsNullOrWhiteSpace(Login.Usuario) ||
                string.IsNullOrWhiteSpace(Login.Contrasena))
            {
                Mensaje = "Introduce usuario y contraseña.";
                return;
            }

            try
            {
                LoginResponseModel respuesta =
                    await _authService.LoginAsync(Login);

                if (respuesta != null && !string.IsNullOrEmpty(respuesta.Token))
                {
                    AuthSession.Token = respuesta.Token;

                    LoginCorrecto?.Invoke();
                }
            }
            catch (HttpRequestException ex)
            {
                Mensaje = ex.Message;
            }
            catch (TaskCanceledException)
            {
                Mensaje = "La API no responde. Comprueba que esté iniciada.";
            }
            catch (JsonException ex)
            {
                Mensaje = ex.Message;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string nombre)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(nombre));
        }
    }
}
