
using Proyecto.WPF.ViewModel;
using System.Windows;
using System.Windows.Controls;

namespace Proyecto.WPF.View
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();

            var vm = new LoginViewModel();

            DataContext = vm;

            vm.LoginCorrecto += () =>
            {
                PrincipalWindow ventana = new PrincipalWindow();
                ventana.Show();

                this.Close();
            };
        }

        private void PasswordInput_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (sender is PasswordBox passwordBox &&
                passwordBox.DataContext is LoginViewModel vm)
            {
                vm.Login.Contrasena = passwordBox.Password;
            }
        }

        private void Registro_Click(object sender, RoutedEventArgs e)
        {
            RegistroWindow ventanaRegistro = new RegistroWindow();

            ventanaRegistro.Show();

            this.Close();
       }
    }
}
