
using Proyecto.WPF.Services;
using System;
using System.Windows;

namespace Proyecto.WPF.View
{
    public partial class MasterWindow : Window
    {
        private readonly CancionApiService _cancionService;

        public MasterWindow()
        {
            InitializeComponent();

            _cancionService = new CancionApiService();

            Loaded += MasterWindow_Loaded;
        }

        private async void MasterWindow_Loaded(
            object sender,
            RoutedEventArgs e)
        {
            await CargarCancionesAsync();
        }

        private async Task CargarCancionesAsync()
        {
            try
            {
                dgCanciones.ItemsSource =
                    await _cancionService.ObtenerCancionesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar las canciones: " + ex.Message,
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }

        private void NuevaCancion_Click(
            object sender,
            RoutedEventArgs e)
        {
            DetailWindow ventana = new DetailWindow();

            ventana.ShowDialog();

            // Volvemos a cargar la lista al cerrar el formulario.
            _ = CargarCancionesAsync();
        }
    }
}
