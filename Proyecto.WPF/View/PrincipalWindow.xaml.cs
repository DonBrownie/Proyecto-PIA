
using Proyecto.WPF.Services;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Proyecto.WPF.View
{
    public partial class PrincipalWindow : Window
    {
        private readonly McpChatService _chatService = new();

        public PrincipalWindow()
        {
            InitializeComponent();
        }

        private async void Enviar_Click(object sender, RoutedEventArgs e)
        {
            string mensaje = txtMensaje.Text.Trim();
            if (string.IsNullOrWhiteSpace(mensaje))
            {
                return;
            }

            AgregarMensaje(mensaje, esUsuario: true);
            txtMensaje.Clear();
            btnEnviar.IsEnabled = false;
            btnEnviar.Content = "...";

            try
            {
                string respuesta = await _chatService.ConsultarAsync(mensaje);
                AgregarMensaje(respuesta, esUsuario: false);
            }
            catch (Exception ex)
            {
                AgregarMensaje($"No se pudo completar la consulta MCP: {ex.Message}", esUsuario: false);
            }
            finally
            {
                btnEnviar.IsEnabled = true;
                btnEnviar.Content = "Enviar";
            }
        }

        private void AgregarMensaje(string mensaje, bool esUsuario)
        {
            var texto = new TextBlock
            {
                Text = mensaje,
                Foreground = Brushes.White,
                FontSize = 15,
                Padding = new Thickness(12),
                Margin = new Thickness(0, 10, 0, 10),
                TextWrapping = TextWrapping.Wrap,
                MaxWidth = 600
            };
            var burbuja = new Border
            {
                Background = esUsuario
                    ? new SolidColorBrush(Color.FromRgb(41, 41, 41))
                    : new SolidColorBrush(Color.FromRgb(40, 65, 48)),
                CornerRadius = new CornerRadius(12),
                Child = texto,
                HorizontalAlignment = esUsuario ? HorizontalAlignment.Right : HorizontalAlignment.Left,
                MaxWidth = 640
            };

            PanelMensajes.Children.Add(burbuja);
        }

        private void Chat_Click(object sender, RoutedEventArgs e)
        {
            pestanas.SelectedItem = tabChat;
        }

        private void GestionDatos_Click(object sender, RoutedEventArgs e)
        {
            pestanas.SelectedItem = tabGestion;
        }
    }
}
