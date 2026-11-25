using System.Windows;
using Proyecto.WPF.ViewModel;

namespace Proyecto.WPF.View
{
    public partial class RegistroWindow : Window
    {
        public RegistroWindow()
        {
            InitializeComponent();

            DataContext = new RegistroViewModel();
        }

        private void txtContrasena_PasswordChanged(
            object sender,
            RoutedEventArgs e)
        {
            if (DataContext is RegistroViewModel vm)
            {
                vm.Contrasena = txtContrasena.Password;
            }
        }

        private void CambiarLogin(object sender, RoutedEventArgs e)
        {
            LoginWindow lw = new LoginWindow();

            lw.Show();

            this.Close();
        }
    }


}