using System.Windows;
using ControlIngresos.Data;
using ControlIngresos.Models;

namespace ControlIngresos.Views
{
    public partial class ConductorRegistroWindow : Window
    {
        public ConductorRegistroWindow()
        {
            InitializeComponent();
        }

        private void BtnGuardar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtNombreConductor.Text) ||
                string.IsNullOrWhiteSpace(TxtLicencia.Text) ||
                string.IsNullOrWhiteSpace(TxtTransporte.Text))
            {
                MessageBox.Show("Todos los campos son obligatorios.", "Validación de datos",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var conductor = new Conductor
            {
                Id = Repositorio.SiguienteIdConductor(),
                NombreConductor = TxtNombreConductor.Text.Trim(),
                Licencia = TxtLicencia.Text.Trim(),
                Transporte = TxtTransporte.Text.Trim()
            };

            Repositorio.Conductores.Add(conductor);
            MessageBox.Show("Conductor registrado correctamente.", "Éxito",
                MessageBoxButton.OK, MessageBoxImage.Information);

            TxtNombreConductor.Clear();
            TxtLicencia.Clear();
            TxtTransporte.Clear();
        }

        private void BtnVerLista_Click(object sender, RoutedEventArgs e)
            => new ConductorListaWindow().Show();

        private void BtnCerrar_Click(object sender, RoutedEventArgs e) => Close();
    }
}
