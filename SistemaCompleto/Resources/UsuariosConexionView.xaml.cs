using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SistemaCompleto.Resources
{
    public partial class UsuariosConexionView : UserControl
    {
        public UsuariosConexionView()
        {
            InitializeComponent();
            // Carga los datos en las tablas al inicializar el componente
            CargarDatosTablas();
        }

        // ==========================================
        // SIMULACIÓN DE DATOS PARA LAS TABLAS
        // ==========================================
        private void CargarDatosTablas()
        {
            // Datos para la pestaña "REGISTRO DE USUARIOS" (dgUsuarios)
            dgUsuarios.ItemsSource = new List<object>
            {
                new { TipoPersona = "Natural", Documento = "45789123", Titular = "JUAN CARLOS PÉREZ GARCÍA", Celular = "987654321" },
                new { TipoPersona = "Jurídica", Documento = "20123456789", Titular = "INVERSIONES ARKENNA S.A.C.", Celular = "955123456" },
                new { TipoPersona = "Natural", Documento = "00124578", Titular = "MARIA ELENA SOLIS RAMOS", Celular = "944556677" }
            };

            // Datos para la pestaña "PADRÓN DE CONEXIONES" (dgPadron)
            dgPadron.ItemsSource = new List<object>
            {
                new { Inscripcion = "10050", TipoPersona = "Natural", Documento = "45789123", Titular = "JUAN CARLOS PÉREZ GARCÍA", TipoVia = "Avenida", NombreVia = "Av. Los Maestros", Sector = "San Joaquín", Distrito = "ICA" },
                new { Inscripcion = "10051", TipoPersona = "Jurídica", Documento = "20123456789", Titular = "INVERSIONES ARKENNA S.A.C.", TipoVia = "Calle", NombreVia = "Libertad", Sector = "Centro", Distrito = "PARCONA" }
            };

            // Datos para la pestaña "REPORTE DE USUARIO" (dgReporteCompleto)
            dgReporteCompleto.ItemsSource = new List<object>
            {
                new { TipoPersona = "Natural", TipoDoc = "DNI", NroDoc = "45789123", Ruc = "-", Titular = "JUAN CARLOS PÉREZ GARCÍA", ApePat = "Pérez", ApeMat = "García", Nombres = "Juan Carlos", Celular = "987654321", Fijo = "056-123456", Email = "jperez@mail.com", Estado = "ACTIVO", Observacion = "Sin deuda pendiente" },
                new { TipoPersona = "Jurídica", TipoDoc = "RUC", NroDoc = "20123456789", Ruc = "20123456789", Titular = "INVERSIONES ARKENNA S.A.C.", ApePat = "-", ApeMat = "-", Nombres = "Gerente General", Celular = "955123456", Fijo = "056-654321", Email = "contacto@arkenna.com", Estado = "ACTIVO", Observacion = "Usuario Premium" }
            };
        }

        // ==========================================
        // LÓGICA DE NAVEGACIÓN SUPERIOR (LOS 4 BOTONES)
        // ==========================================
        private void Navegacion_Checked(object sender, RoutedEventArgs e)
        {
            if (GridRegistro == null || GridReporte == null || GridDatosConexion == null || GridPadron == null) return;

            // Ocultamos todas por defecto
            GridRegistro.Visibility = Visibility.Collapsed;
            GridReporte.Visibility = Visibility.Collapsed;
            GridDatosConexion.Visibility = Visibility.Collapsed;
            GridPadron.Visibility = Visibility.Collapsed;

            // Mostramos la que corresponda según el botón
            if (rbRegistro.IsChecked == true)
                GridRegistro.Visibility = Visibility.Visible;
            else if (rbReporte.IsChecked == true)
                GridReporte.Visibility = Visibility.Visible;
            else if (rbDatos.IsChecked == true)
                GridDatosConexion.Visibility = Visibility.Visible;
            else if (rbPadron.IsChecked == true)
                GridPadron.Visibility = Visibility.Visible;
        }

        // ==========================================
        // APERTURA Y CIERRES DE FORMULARIOS MODALES
        // ==========================================
        private void BtnAbrirForm_Click(object sender, RoutedEventArgs e)
        {
            LimpiarFormularioUsuario();
            if (GridFormularioModal != null) GridFormularioModal.Visibility = Visibility.Visible;
        }

        private void BtnCerrarForm_Click(object sender, RoutedEventArgs e)
        {
            if (GridFormularioModal != null) GridFormularioModal.Visibility = Visibility.Collapsed;
        }

        private void BtnAbrirFormDatos_Click(object sender, RoutedEventArgs e)
        {
            if (GridFormularioDatos != null) GridFormularioDatos.Visibility = Visibility.Visible;
        }

        private void BtnCerrarFormDatos_Click(object sender, RoutedEventArgs e)
        {
            if (GridFormularioDatos != null) GridFormularioDatos.Visibility = Visibility.Collapsed;
        }

        // ==========================================
        // MENSAJES EMERGENTES MODERNOS
        // ==========================================
        private void MostrarMensaje(string titulo, string mensaje, bool esError)
        {
            if (GridMensajePersonalizado == null) return;

            txtMensajeTitulo.Text = titulo;
            txtMensajeTexto.Text = mensaje;

            if (esError)
            {
                txtMensajeIcono.Text = "⚠️";
                txtMensajeIcono.Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#E53935"));
            }
            else
            {
                txtMensajeIcono.Text = "✔️";
                txtMensajeIcono.Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#38B2AC"));
            }

            GridMensajePersonalizado.Visibility = Visibility.Visible;
        }

        private void BtnCerrarMensaje_Click(object sender, RoutedEventArgs e)
        {
            if (GridMensajePersonalizado != null) GridMensajePersonalizado.Visibility = Visibility.Collapsed;
        }

        // ==========================================
        // RESTRICCIONES DE TECLADO 
        // ==========================================
        private void SoloNumeros_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void SoloLetras_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^a-zA-ZñÑáéíóúÁÉÍÓÚ ]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        // ==========================================
        // DINAMISMO MODAL DE USUARIOS Y RELACIONADO
        // ==========================================
        private void CbTipoPersona_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (txtNroDocumento == null || cbTipoDoc == null) return;

            if (cbTipoPersona.SelectedIndex == 1) // Jurídica
            {
                cbTipoDoc.SelectedIndex = 1;
                txtApellidoPaterno.IsEnabled = false;
                txtApellidoMaterno.IsEnabled = false;
                txtApellidoPaterno.Text = "";
                txtApellidoMaterno.Text = "";
            }
            else // Natural
            {
                cbTipoDoc.SelectedIndex = 0;
                txtApellidoPaterno.IsEnabled = true;
                txtApellidoMaterno.IsEnabled = true;
            }
        }

        private void CbTipoDoc_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (txtNroDocumento == null) return;
            if (cbTipoDoc.SelectedIndex == 0) txtNroDocumento.MaxLength = 8;
            else if (cbTipoDoc.SelectedIndex == 1) txtNroDocumento.MaxLength = 11;
            else txtNroDocumento.MaxLength = 12;
        }

        private void CbRelacionado_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (PanelRelacionado == null) return;

            if (cbRelacionado.SelectedIndex == 0) // Ninguno
            {
                PanelRelacionado.Visibility = Visibility.Collapsed;
                if (txtNroDocumentoRelacionado != null) txtNroDocumentoRelacionado.Text = "";
                if (txtApellidoPaternoRelacionado != null) txtApellidoPaternoRelacionado.Text = "";
                if (txtApellidoMaternoRelacionado != null) txtApellidoMaternoRelacionado.Text = "";
                if (txtNombresRelacionado != null) txtNombresRelacionado.Text = "";
            }
            else
            {
                PanelRelacionado.Visibility = Visibility.Visible;
            }
        }

        // ==========================================
        // BOTONES DE GUARDAR
        // ==========================================
        private void BtnGuardarUsuario_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNroDocumento.Text))
                    throw new Exception("El número de documento principal es obligatorio.");

                if (string.IsNullOrWhiteSpace(txtNombres.Text))
                    throw new Exception("Debe ingresar el Nombre completo del usuario.");

                if (cbRelacionado.SelectedIndex != 0 && string.IsNullOrWhiteSpace(txtNroDocumentoRelacionado.Text))
                    throw new Exception("Ha seleccionado un Relacionado. Su número de documento es obligatorio.");

                MostrarMensaje("Registro Exitoso", "El usuario ha sido registrado y validado correctamente en la base de datos.", false);
                if (GridFormularioModal != null) GridFormularioModal.Visibility = Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error de Validación", ex.Message, true);
            }
        }

        private void BtnGuardarDatos_Click(object sender, RoutedEventArgs e)
        {
            MostrarMensaje("Datos Guardados", "Los datos de conexión y catastro se han vinculado correctamente.", false);
            if (GridFormularioDatos != null) GridFormularioDatos.Visibility = Visibility.Collapsed;
        }

        // ==========================================
        // LIMPIEZA
        // ==========================================
        private void LimpiarFormularioUsuario()
        {
            if (cbTipoPersona != null) cbTipoPersona.SelectedIndex = 0;
            if (cbTipoDoc != null) cbTipoDoc.SelectedIndex = 0;
            if (cbRelacionado != null) cbRelacionado.SelectedIndex = 0;

            if (txtNroDocumento != null) txtNroDocumento.Text = string.Empty;
            if (txtApellidoPaterno != null) txtApellidoPaterno.Text = string.Empty;
            if (txtApellidoMaterno != null) txtApellidoMaterno.Text = string.Empty;
            if (txtNombres != null) txtNombres.Text = string.Empty;
            if (txtTitular != null) txtTitular.Text = string.Empty;
            if (txtNroContacto != null) txtNroContacto.Text = string.Empty;
            if (txtCorreoElectronico != null) txtCorreoElectronico.Text = string.Empty;
            if (txtObservaciones != null) txtObservaciones.Text = string.Empty;
        }
    }
}