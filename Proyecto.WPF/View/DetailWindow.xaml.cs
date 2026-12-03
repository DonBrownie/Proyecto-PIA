
using Proyecto.Datos.Models;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace Proyecto.WPF.View
{
    public partial class DetailWindow : Window
    {
        public Cancion? Resultado { get; private set; }

        public DetailWindow(Cancion? cancion = null)
        {
            InitializeComponent();
            Resultado = cancion;
            if (cancion is not null)
            {
                Title = "Editar canción";
                CargarCancion(cancion);
            }
        }

        private void CargarCancion(Cancion cancion)
        {
            txtTitulo.Text = cancion.Titulo;
            txtArtista.Text = cancion.Artista;
            txtGenero.Text = cancion.Genero;
            txtAlbumName.Text = cancion.AlbumName;
            txtTimeSignature.Text = cancion.TimeSignature.ToString(CultureInfo.CurrentCulture);
            txtDuracionMs.Text = cancion.DuracionMs.ToString(CultureInfo.CurrentCulture);
            txtAnio.Text = cancion.Anio.ToString(CultureInfo.CurrentCulture);
            txtPopularidad.Text = cancion.Popularidad.ToString(CultureInfo.CurrentCulture);
            chkExplicita.IsChecked = cancion.Explicita;
            txtBailabilidad.Text = cancion.Bailabilidad.ToString(CultureInfo.CurrentCulture);
            txtEnergia.Text = cancion.Energia.ToString(CultureInfo.CurrentCulture);
            txtTonalidad.Text = cancion.Tonalidad.ToString(CultureInfo.CurrentCulture);
            txtVolumenDb.Text = cancion.VolumenDb.ToString(CultureInfo.CurrentCulture);
            txtModo.Text = cancion.Modo.ToString(CultureInfo.CurrentCulture);
            txtHabla.Text = cancion.Habla.ToString(CultureInfo.CurrentCulture);
            txtAcustica.Text = cancion.Acustica.ToString(CultureInfo.CurrentCulture);
            txtInstrumentalidad.Text = cancion.Instrumentalidad.ToString(CultureInfo.CurrentCulture);
            txtDirecto.Text = cancion.Directo.ToString(CultureInfo.CurrentCulture);
            txtValencia.Text = cancion.Valencia.ToString(CultureInfo.CurrentCulture);
            txtTempo.Text = cancion.Tempo.ToString(CultureInfo.CurrentCulture);
        }

        private void Cancelar_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Guardar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitulo.Text) || string.IsNullOrWhiteSpace(txtArtista.Text))
            {
                MessageBox.Show("El título y el artista son obligatorios.", "Datos incompletos", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!LeerInt(txtDuracionMs, "Duración", out int duracion) ||
                !LeerInt(txtAnio, "Año", out int anio) ||
                !LeerInt(txtPopularidad, "Popularidad", out int popularidad) ||
                !LeerInt(txtTimeSignature, "Compás", out int timeSignature) ||
                !LeerDouble(txtBailabilidad, "Bailabilidad", out double bailabilidad) ||
                !LeerDouble(txtEnergia, "Energía", out double energia) ||
                !LeerInt(txtTonalidad, "Tonalidad", out int tonalidad) ||
                !LeerDouble(txtVolumenDb, "Volumen", out double volumenDb) ||
                !LeerInt(txtModo, "Modo", out int modo) ||
                !LeerDouble(txtHabla, "Habla", out double habla) ||
                !LeerDouble(txtAcustica, "Acústica", out double acustica) ||
                !LeerDouble(txtInstrumentalidad, "Instrumentalidad", out double instrumentalidad) ||
                !LeerDouble(txtDirecto, "Directo", out double directo) ||
                !LeerDouble(txtValencia, "Valencia", out double valencia) ||
                !LeerDouble(txtTempo, "Tempo", out double tempo))
            {
                return;
            }

            if (popularidad is < 0 or > 100 || tonalidad is < -1 or > 11 || modo is < 0 or > 1 ||
                bailabilidad is < 0 or > 1 || energia is < 0 or > 1 || habla is < 0 or > 1 ||
                acustica is < 0 or > 1 || instrumentalidad is < 0 or > 1 || directo is < 0 or > 1 ||
                valencia is < 0 or > 1 || duracion < 0 || tempo < 0)
            {
                MessageBox.Show("Revisa los valores: popularidad 0-100, características 0-1, tonalidad -1-11 y modo 0-1.", "Valores no válidos", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Resultado = new Cancion
            {
                Id = Resultado?.Id ?? 0,
                DatasetId = Resultado?.DatasetId,
                MySqlId = Resultado?.MySqlId,
                SpotifyId = Resultado?.SpotifyId ?? string.Empty,
                Titulo = txtTitulo.Text.Trim(),
                Artista = txtArtista.Text.Trim(),
                AlbumName = txtAlbumName.Text.Trim(),
                TimeSignature = timeSignature,
                Genero = txtGenero.Text.Trim(),
                DuracionMs = duracion,
                Anio = anio,
                Popularidad = popularidad,
                Explicita = chkExplicita.IsChecked == true,
                Bailabilidad = bailabilidad,
                Energia = energia,
                Tonalidad = tonalidad,
                VolumenDb = volumenDb,
                Modo = modo,
                Habla = habla,
                Acustica = acustica,
                Instrumentalidad = instrumentalidad,
                Directo = directo,
                Valencia = valencia,
                Tempo = tempo
            };

            DialogResult = true;
        }

        private static bool LeerInt(TextBox campo, string etiqueta, out int valor)
        {
            if (string.IsNullOrWhiteSpace(campo.Text))
            {
                valor = 0;
                return true;
            }

            if (int.TryParse(campo.Text, NumberStyles.Integer, CultureInfo.CurrentCulture, out valor))
            {
                return true;
            }

            MessageBox.Show($"Introduce un número entero válido para {etiqueta}.", "Valor no válido", MessageBoxButton.OK, MessageBoxImage.Warning);
            campo.Focus();
            return false;
        }

        private static bool LeerDouble(TextBox campo, string etiqueta, out double valor)
        {
            if (string.IsNullOrWhiteSpace(campo.Text))
            {
                valor = 0;
                return true;
            }

            if (double.TryParse(campo.Text, NumberStyles.Float, CultureInfo.CurrentCulture, out valor) && double.IsFinite(valor))
            {
                return true;
            }

            MessageBox.Show($"Introduce un número válido para {etiqueta}.", "Valor no válido", MessageBoxButton.OK, MessageBoxImage.Warning);
            campo.Focus();
            return false;
        }
    }
}
