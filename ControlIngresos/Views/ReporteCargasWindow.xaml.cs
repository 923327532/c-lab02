using System.Collections.Generic;
using System.Linq;
using System.Windows;
using ControlIngresos.Data;

namespace ControlIngresos.Views
{
    public class CargaResumen
    {
        public string Placa { get; set; } = string.Empty;
        public string Conductor { get; set; } = string.Empty;
        public string Producto { get; set; } = string.Empty;
        public double PesoIngreso { get; set; }
        public double PesoSalida { get; set; }
        public double CargaNeta => PesoIngreso - PesoSalida;
    }

    public partial class ReporteCargasWindow : Window
    {
        public ReporteCargasWindow()
        {
            InitializeComponent();
            CargarResumen();
        }

        private void CargarResumen()
        {
            var resumen = new List<CargaResumen>();

            foreach (var ingreso in Repositorio.Ingresos)
            {
                var salidaRelacionada = Repositorio.Salidas
                    .FirstOrDefault(s => s.Placa == ingreso.Placa && s.NombreConductor == ingreso.NombreConductor);

                resumen.Add(new CargaResumen
                {
                    Placa = ingreso.Placa,
                    Conductor = ingreso.NombreConductor,
                    Producto = ingreso.Producto,
                    PesoIngreso = ingreso.PesoIngreso,
                    PesoSalida = salidaRelacionada?.PesoSalida ?? 0
                });
            }

            DgCargas.ItemsSource = resumen;
        }
    }
}
