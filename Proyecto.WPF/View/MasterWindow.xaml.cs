
using Proyecto.Datos.Models;
using Proyecto.WPF.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace Proyecto.WPF.View
{
    public partial class MasterWindow : UserControl
    {
        private readonly CancionApiService _cancionService;
        private List<Cancion> _canciones = new();

        public MasterWindow()
        {
            InitializeComponent();
            _cancionService = new CancionApiService();
            Loaded += MasterWindow_Loaded;
        }

        private async void MasterWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await CargarCancionesAsync();
            try
            {
                await ActualizarModoAsync();
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo consultar el modo de persistencia", ex);
            }
        }

        private async Task CargarCancionesAsync()
        {
            try
            {
                _canciones = await _cancionService.ObtenerCancionesAsync();
                ICollectionView vista = CollectionViewSource.GetDefaultView(_canciones);
                vista.Filter = elemento => elemento is Cancion cancion &&
                    (string.IsNullOrWhiteSpace(txtBuscar.Text) ||
                     cancion.Titulo.Contains(txtBuscar.Text, StringComparison.OrdinalIgnoreCase) ||
                     cancion.Artista.Contains(txtBuscar.Text, StringComparison.OrdinalIgnoreCase));
                dgCanciones.ItemsSource = vista;
            }
            catch (Exception ex)
            {
                MostrarError("Error al cargar las canciones", ex);
            }
        }

        private void Buscar_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (dgCanciones.ItemsSource is ICollectionView vista)
            {
                vista.Refresh();
            }
        }

        private async void CambiarModo_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string modoActual = await _cancionService.ObtenerModoAsync();
                string modoNuevo = modoActual == "DataSet" ? "MySql" : "DataSet";
                await _cancionService.CambiarModoAsync(modoNuevo);
                await ActualizarModoAsync();
                await CargarCancionesAsync();
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo cambiar el modo de persistencia", ex);
            }
        }

        private async void Configuracion_Click(object sender, RoutedEventArgs e)
        {
            var ventana = new ConfiguracionWindow { Owner = Window.GetWindow(this) };
            ventana.ShowDialog();
            await CargarCancionesAsync();
            try
            {
                await ActualizarModoAsync();
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo consultar el modo de persistencia", ex);
            }
        }

        private async void NuevaCancion_Click(object sender, RoutedEventArgs e)
        {
            await AbrirDetalleAsync(null);
        }

        private async void EditarCancion_Click(object sender, RoutedEventArgs e)
        {
            if (dgCanciones.SelectedItem is not Cancion cancion)
            {
                MessageBox.Show("Selecciona una canción para editar.", "Editar canción", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            await AbrirDetalleAsync(cancion);
        }

        private async Task AbrirDetalleAsync(Cancion? cancion)
        {
            var ventana = new DetailWindow(cancion) { Owner = Window.GetWindow(this) };
            if (ventana.ShowDialog() != true || ventana.Resultado is not Cancion resultado)
            {
                return;
            }

            try
            {
                if (resultado.Id == 0)
                {
                    await _cancionService.AgregarAsync(resultado);
                }
                else
                {
                    await _cancionService.ActualizarAsync(resultado);
                }

                await CargarCancionesAsync();
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo guardar la canción", ex);
            }
        }

        private async void EliminarCancion_Click(object sender, RoutedEventArgs e)
        {
            if (dgCanciones.SelectedItem is not Cancion cancion)
            {
                MessageBox.Show("Selecciona una canción para eliminar.", "Eliminar canción", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (MessageBox.Show($"¿Quieres eliminar '{cancion.Titulo}'?", "Eliminar canción", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                await _cancionService.EliminarAsync(cancion.Id);
                await CargarCancionesAsync();
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo eliminar la canción", ex);
            }
        }

        private async Task ActualizarModoAsync()
        {
            string modo = await _cancionService.ObtenerModoAsync();
            btnModo.Content = modo == "DataSet" ? "Modo: DataSet" : "Modo: MySQL";
        }

        private static void MostrarError(string titulo, Exception ex)
        {
            MessageBox.Show($"{titulo}: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
