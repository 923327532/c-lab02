using System.Windows;
using ControlIngresos.Data;
using ControlIngresos.Models;

namespace ControlIngresos.Views
{
    public partial class TransportistaWindow : Window
    {
        public TransportistaWindow()
        {
            InitializeComponent();
            DgTransportistas.ItemsSource = Repositorio.Transportistas;
        }

        private void BtnAgregar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtRazonSocial.Text) || string.IsNullOrWhiteSpace(TxtRuc.Text))
            {
                MessageBox.Show("Razón social y RUC son obligatorios.", "Validación de datos",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Repositorio.Transportistas.Add(new Transportista
            {
                Id = Repositorio.SiguienteIdTransportista(),
                RazonSocial = TxtRazonSocial.Text.Trim(),
                Ruc = TxtRuc.Text.Trim(),
                Contacto = TxtContacto.Text.Trim()
            });

            DgTransportistas.Items.Refresh();
            TxtRazonSocial.Clear();
            TxtRuc.Clear();
            TxtContacto.Clear();
        }

        private void BtnCerrar_Click(object sender, RoutedEventArgs e) => Close();
    }
}
