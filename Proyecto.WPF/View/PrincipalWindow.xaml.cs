
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Proyecto.WPF.View
{
    public partial class PrincipalWindow : Window
    {
        public PrincipalWindow()
        {
            InitializeComponent();
        }

        private void Enviar_Click(object sender, RoutedEventArgs e)
        {
            string mensaje = txtMensaje.Text.Trim();

            if (string.IsNullOrWhiteSpace(mensaje))
            {
                return;
            }

            // Crear el mensaje del usuario
            TextBlock textoUsuario = new TextBlock
            {
                Text = mensaje,
                Foreground = Brushes.White,
                FontSize = 16,
                Background = new SolidColorBrush(
                    Color.FromRgb(41, 41, 41)),
                Padding = new Thickness(12),
                Margin = new Thickness(0, 10, 0, 10),
                TextWrapping = TextWrapping.Wrap,
                HorizontalAlignment = HorizontalAlignment.Right,
                MaxWidth = 500
            };

            // Añadirlo al panel de mensajes
            PanelMensajes.Children.Add(textoUsuario);

            // Limpiar la caja de texto
            txtMensaje.Clear();
        }

        private void GestionDatos_Click(object sender, RoutedEventArgs e)
        {
            MasterWindow ventana = new MasterWindow();
            ventana.Show();

            //this.Close();
        }
    }
}
