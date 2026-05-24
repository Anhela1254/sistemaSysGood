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
            // Verificamos que el botón y su Tag no sean nulos para evitar la advertencia CS8600
            if (sender is RadioButton btn && btn.Tag != null)
            {
                string tag = btn.Tag.ToString() ?? string.Empty;

                // Navegación entre archivos de la carpeta Resources usando los nuevos Tags (emojis)
                switch (tag)
                {
                    case "👥":
                        MainContentArea.Content = new Resources.UsuariosConexionView();
                        break;
                    case "💵":
                        MainContentArea.Content = new Resources.OperacionesCajaView();
                        break;
                    case "📄":
                        MainContentArea.Content = new Resources.GenerarFacturacionView();
                        break;
                    case "⚙️":
                        MainContentArea.Content = new Resources.ConfiguracionView();
                        break;
                        // Puedes agregar los demás casos (⚖️, 📍, 📊) a medida que crees esas vistas
                }
            }
        }
    }
}