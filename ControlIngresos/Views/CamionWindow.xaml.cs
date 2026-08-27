using System.Globalization;
using System.Windows;
using ControlIngresos.Data;
using ControlIngresos.Models;

namespace ControlIngresos.Views
{
    public partial class CamionWindow : Window
    {
        public CamionWindow()
        {
            InitializeComponent();
            DgCamiones.ItemsSource = Repositorio.Camiones;
        }

        private void BtnAgregar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtPlaca.Text) ||
                !double.TryParse(TxtCapacidad.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out double capacidad))
            {
                MessageBox.Show("Ingrese una placa válida y una capacidad numérica.", "Validación de datos",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Repositorio.Camiones.Add(new Camion
            {
                Id = Repositorio.SiguienteIdCamion(),
                Placa = TxtPlaca.Text.Trim().ToUpper(),
                Marca = TxtMarca.Text.Trim(),
                CapacidadTn = capacidad
            });

            DgCamiones.Items.Refresh();
            TxtPlaca.Clear();
            TxtMarca.Clear();
            TxtCapacidad.Clear();
        }

        private void BtnCerrar_Click(object sender, RoutedEventArgs e) => Close();
    }
}
