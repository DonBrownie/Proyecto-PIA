using Microsoft.Win32;
using Proyecto.WPF.Services;
using System;
using System.IO;
using System.Windows;

namespace Proyecto.WPF.View;

public partial class ConfiguracionWindow : Window
{
    private readonly CancionApiService _cancionService = new();
    private string _modo = "DataSet";

    public ConfiguracionWindow()
    {
        InitializeComponent();
        Loaded += ConfiguracionWindow_Loaded;
    }

    private async void ConfiguracionWindow_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            await ActualizarModoAsync();
        }
        catch (Exception ex)
        {
            MostrarError(ex);
        }
    }

    private async void CambiarModo_Click(object sender, RoutedEventArgs e)
    {
        string nuevoModo = _modo == "DataSet" ? "MySql" : "DataSet";
        try
        {
            _modo = await _cancionService.CambiarModoAsync(nuevoModo);
            ActualizarTextoModo();
            txtEstado.Text = "Modo de persistencia actualizado.";
        }
        catch (Exception ex)
        {
            MostrarError(ex);
        }
    }

    private async void ImportarCsv_Click(object sender, RoutedEventArgs e)
    {
        var dialogo = new OpenFileDialog
        {
            Title = "Seleccionar archivo CSV",
            Filter = "Archivos CSV (*.csv)|*.csv",
            DefaultExt = ".csv",
            CheckFileExists = true,
            Multiselect = false
        };

        if (dialogo.ShowDialog(this) == true)
        {
            await ImportarArchivoAsync(dialogo.FileName);
        }
    }

    private async Task ImportarArchivoAsync(string ruta)
    {
        try
        {
            int importadas = await _cancionService.ImportarCsvAsync(ruta);
            txtEstado.Text = $"Se importaron {importadas} canciones en modo {_modo}.";
        }
        catch (Exception ex)
        {
            MostrarError(ex);
        }
    }

    private async void Migrar_Click(object sender, RoutedEventArgs e)
    {
        if (_modo != "DataSet")
        {
            MessageBox.Show("Activa el modo DataSet antes de migrar sus datos.", "Migrar datos", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        if (MessageBox.Show("Se combinarán las canciones del DataSet con MySQL. ¿Continuar?", "Migrar a MySQL", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
        {
            return;
        }

        try
        {
            int migradas = await _cancionService.MigrarAMySqlAsync();
            await ActualizarModoAsync();
            txtEstado.Text = $"Se migraron {migradas} canciones a MySQL.";
        }
        catch (Exception ex)
        {
            MostrarError(ex);
        }
    }

    private async Task ActualizarModoAsync()
    {
        _modo = await _cancionService.ObtenerModoAsync();
        ActualizarTextoModo();
    }

    private void ActualizarTextoModo()
    {
        txtModo.Text = _modo == "DataSet"
            ? "DataSet · desconectado / memoria"
            : "MySQL · Entity Framework";
        btnCambiarModo.Content = _modo == "DataSet"
            ? "Cambiar a MySQL"
            : "Cambiar a DataSet";
    }

    private void MostrarError(Exception ex)
    {
        txtEstado.Text = ex.Message;
        MessageBox.Show(ex.Message, "Error de persistencia", MessageBoxButton.OK, MessageBoxImage.Error);
    }
}
