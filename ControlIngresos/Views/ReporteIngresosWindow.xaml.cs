using System;
using System.Linq;
using System.Windows;
using ControlIngresos.Data;

namespace ControlIngresos.Views
{
    public partial class ReporteIngresosWindow : Window
    {
        public ReporteIngresosWindow()
        {
            InitializeComponent();
            DgIngresos.ItemsSource = Repositorio.Ingresos;
        }

        private void BtnBuscar_Click(object sender, RoutedEventArgs e)
        {
            var query = Repositorio.Ingresos.AsEnumerable();

            if (DpFechaInicio.SelectedDate.HasValue)
                query = query.Where(i => i.FechaHora.Date >= DpFechaInicio.SelectedDate.Value.Date);

            if (DpFechaFin.SelectedDate.HasValue)
                query = query.Where(i => i.FechaHora.Date <= DpFechaFin.SelectedDate.Value.Date);

            if (!string.IsNullOrWhiteSpace(TxtPlaca.Text))
                query = query.Where(i => i.Placa.Contains(TxtPlaca.Text.Trim(), StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(TxtConductor.Text))
                query = query.Where(i => i.NombreConductor.Contains(TxtConductor.Text.Trim(), StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(TxtProducto.Text))
                query = query.Where(i => i.Producto.Contains(TxtProducto.Text.Trim(), StringComparison.OrdinalIgnoreCase));

            var resultado = query.ToList();
            DgIngresos.ItemsSource = resultado;

            if (resultado.Count == 0)
                MessageBox.Show("No se encontraron ingresos con los filtros indicados.", "Búsqueda",
                    MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            DpFechaInicio.SelectedDate = null;
            DpFechaFin.SelectedDate = null;
            TxtPlaca.Clear();
            TxtConductor.Clear();
            TxtProducto.Clear();
            DgIngresos.ItemsSource = Repositorio.Ingresos;
        }
    }
}
