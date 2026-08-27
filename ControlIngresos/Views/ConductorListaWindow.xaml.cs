using System.Windows;
using ControlIngresos.Data;

namespace ControlIngresos.Views
{
    public partial class ConductorListaWindow : Window
    {
        public ConductorListaWindow()
        {
            InitializeComponent();
            DgConductores.ItemsSource = Repositorio.Conductores;
        }
    }
}
