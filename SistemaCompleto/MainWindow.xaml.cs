using System.Windows;
using System.Windows.Controls;

namespace SistemaCompleto
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // Carga inicial por defecto
            MainContentArea.Content = new Resources.UsuariosConexionView();
        }

        private void Menu_Click(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton btn)
            {
                TxtModuloActivo.Text = btn.Content.ToString();
                string tag = btn.Tag.ToString();

                // Navegación entre archivos de la carpeta Resources
                switch (tag)
                {
                    case "Usuarios": MainContentArea.Content = new Resources.UsuariosConexionView(); break;
                    case "Caja": MainContentArea.Content = new Resources.OperacionesCajaView(); break;
                    case "Facturacion": MainContentArea.Content = new Resources.GenerarFacturacionView(); break;
                    case "Config": MainContentArea.Content = new Resources.ConfiguracionView(); break;
                }
            }
        }
    }
}