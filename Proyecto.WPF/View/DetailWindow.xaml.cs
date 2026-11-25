
using System.Windows;

namespace Proyecto.WPF.View
{
    public partial class DetailWindow : Window
    {
        public DetailWindow()
        {
            InitializeComponent();
        }

        private void Cancelar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Guardar_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Formulario preparado. Todavía no está conectado al guardado.");
        }
    }
}
