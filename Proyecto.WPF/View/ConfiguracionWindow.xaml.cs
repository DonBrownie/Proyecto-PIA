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
            Title = "Selecciona el dataset de canciones de Kaggle",
            Filter = "Ficheros CSV (*.csv)|*.csv|Todos los ficheros (*.*)|*.*",
            CheckFileExists = true
        };

        if (dialogo.ShowDialog(this) == true)
        {
            await ImportarArchivoAsync(dialogo.FileName);
        }
    }

    private async void ImportarDatasetRaiz_Click(object sender, RoutedEventArgs e)
    {
        string rutaActual = Path.Combine(Directory.GetCurrentDirectory(), "dataset.csv");
        string rutaProyecto = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "dataset.csv"));
        string ruta = File.Exists(rutaActual) ? rutaActual : rutaProyecto;
        if (!File.Exists(ruta))
        {
            MessageBox.Show("No se encontró dataset.csv en la raíz del proyecto. Usa 'Seleccionar otro CSV' para elegirlo manualmente.", "Dataset no encontrado", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        await ImportarArchivoAsync(ruta);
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
