using System;
using System.Linq;
using System.Windows;
using ControlIngresos.Data;

namespace ControlIngresos.Views
{
    public partial class ReporteSalidasWindow : Window
    {
        public ReporteSalidasWindow()
        {
            InitializeComponent();
            DgSalidas.ItemsSource = Repositorio.Salidas;
        }

        private void BtnBuscar_Click(object sender, RoutedEventArgs e)
        {
            var query = Repositorio.Salidas.AsEnumerable();

            if (DpFechaInicio.SelectedDate.HasValue)
                query = query.Where(s => s.FechaHora.Date >= DpFechaInicio.SelectedDate.Value.Date);

            if (DpFechaFin.SelectedDate.HasValue)
                query = query.Where(s => s.FechaHora.Date <= DpFechaFin.SelectedDate.Value.Date);

            if (!string.IsNullOrWhiteSpace(TxtPlaca.Text))
                query = query.Where(s => s.Placa.Contains(TxtPlaca.Text.Trim(), StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(TxtConductor.Text))
                query = query.Where(s => s.NombreConductor.Contains(TxtConductor.Text.Trim(), StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(TxtProducto.Text))
                query = query.Where(s => s.Producto.Contains(TxtProducto.Text.Trim(), StringComparison.OrdinalIgnoreCase));

            var resultado = query.ToList();
            DgSalidas.ItemsSource = resultado;

            if (resultado.Count == 0)
                MessageBox.Show("No se encontraron salidas con los filtros indicados.", "Búsqueda",
                    MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            DpFechaInicio.SelectedDate = null;
            DpFechaFin.SelectedDate = null;
            TxtPlaca.Clear();
            TxtConductor.Clear();
            TxtProducto.Clear();
            DgSalidas.ItemsSource = Repositorio.Salidas;
        }
    }
}
