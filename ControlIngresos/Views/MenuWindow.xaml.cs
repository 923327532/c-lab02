using System.Windows;

namespace ControlIngresos.Views
{
    public partial class MenuWindow : Window
    {
        public MenuWindow()
        {
            InitializeComponent();
        }

        private void MenuIngresos_Click(object sender, RoutedEventArgs e)
            => new IngresoWindow().Show();

        private void MenuSalida_Click(object sender, RoutedEventArgs e)
            => new SalidaWindow().Show();

        private void MenuConductores_Click(object sender, RoutedEventArgs e)
            => new ConductorRegistroWindow().Show();

        private void MenuTransportistas_Click(object sender, RoutedEventArgs e)
            => new TransportistaWindow().Show();

        private void MenuCamiones_Click(object sender, RoutedEventArgs e)
            => new CamionWindow().Show();

        private void MenuProductos_Click(object sender, RoutedEventArgs e)
            => new ProductoWindow().Show();

        private void MenuReporteCargas_Click(object sender, RoutedEventArgs e)
            => new ReporteCargasWindow().Show();

        private void MenuReporteIngresos_Click(object sender, RoutedEventArgs e)
            => new ReporteIngresosWindow().Show();

        private void MenuReporteSalidas_Click(object sender, RoutedEventArgs e)
            => new ReporteSalidasWindow().Show();

        private void MenuSalir_Click(object sender, RoutedEventArgs e)
        {
            var login = new LoginWindow();
            login.Show();
            this.Close();
        }
    }
}
