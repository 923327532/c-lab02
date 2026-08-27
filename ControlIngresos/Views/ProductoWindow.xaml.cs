using System.Windows;
using ControlIngresos.Data;
using ControlIngresos.Models;

namespace ControlIngresos.Views
{
    public partial class ProductoWindow : Window
    {
        public ProductoWindow()
        {
            InitializeComponent();
            DgProductos.ItemsSource = Repositorio.Productos;
        }

        private void BtnAgregar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtNombreProducto.Text))
            {
                MessageBox.Show("Ingrese el nombre del producto.", "Validación de datos",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Repositorio.Productos.Add(new Producto
            {
                Id = Repositorio.SiguienteIdProducto(),
                NombreProducto = TxtNombreProducto.Text.Trim(),
                UnidadMedida = TxtUnidadMedida.Text.Trim()
            });

            DgProductos.Items.Refresh();
            TxtNombreProducto.Clear();
            TxtUnidadMedida.Clear();
        }

        private void BtnCerrar_Click(object sender, RoutedEventArgs e) => Close();
    }
}
