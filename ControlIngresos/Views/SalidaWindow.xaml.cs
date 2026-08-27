using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using ControlIngresos.Data;
using ControlIngresos.Models;

namespace ControlIngresos.Views
{
    public partial class SalidaWindow : Window
    {
        public SalidaWindow()
        {
            InitializeComponent();
        }

        private void BtnGuardar_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidarCampos(out string mensaje))
            {
                MessageBox.Show(mensaje, "Validación de datos", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DateTime fecha = DpFecha.SelectedDate ?? DateTime.Now;
            TimeSpan hora = TimeSpan.TryParse(TxtHora.Text, CultureInfo.InvariantCulture, out var h) ? h : TimeSpan.Zero;

            var salida = new Salida
            {
                Id = Repositorio.SiguienteIdSalida(),
                TipoDocumento = (CmbTipoDocumento.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? string.Empty,
                NumeroDocumento = TxtNumeroDocumento.Text.Trim(),
                Placa = TxtPlaca.Text.Trim().ToUpper(),
                Turno = (CmbTurno.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? string.Empty,
                NombreConductor = TxtNombreConductor.Text.Trim(),
                NombreCliente = TxtNombreCliente.Text.Trim(),
                FechaHora = fecha.Date + hora,
                PesoSalida = double.Parse(TxtPesoSalida.Text.Trim(), CultureInfo.InvariantCulture)
            };

            Repositorio.Salidas.Add(salida);
            MessageBox.Show("Salida registrada correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
            BtnLimpiar_Click(sender, e);
        }

        private bool ValidarCampos(out string mensaje)
        {
            if (CmbTipoDocumento.SelectedItem == null) { mensaje = "Seleccione el tipo de documento."; return false; }
            if (string.IsNullOrWhiteSpace(TxtNumeroDocumento.Text)) { mensaje = "Ingrese el número de documento."; return false; }
            if (string.IsNullOrWhiteSpace(TxtPlaca.Text)) { mensaje = "Ingrese la placa."; return false; }
            if (CmbTurno.SelectedItem == null) { mensaje = "Seleccione el turno."; return false; }
            if (string.IsNullOrWhiteSpace(TxtNombreConductor.Text)) { mensaje = "Ingrese el nombre del conductor."; return false; }
            if (string.IsNullOrWhiteSpace(TxtNombreCliente.Text)) { mensaje = "Ingrese el nombre del cliente."; return false; }
            if (DpFecha.SelectedDate == null) { mensaje = "Seleccione la fecha."; return false; }
            if (!double.TryParse(TxtPesoSalida.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out _))
            {
                mensaje = "El peso de salida debe ser numérico.";
                return false;
            }
            mensaje = string.Empty;
            return true;
        }

        private void BtnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            CmbTipoDocumento.SelectedIndex = -1;
            TxtNumeroDocumento.Clear();
            TxtPlaca.Clear();
            CmbTurno.SelectedIndex = -1;
            TxtNombreConductor.Clear();
            TxtNombreCliente.Clear();
            DpFecha.SelectedDate = null;
            TxtHora.Text = "00:00";
            TxtPesoSalida.Clear();
        }

        private void BtnCerrar_Click(object sender, RoutedEventArgs e) => Close();
    }
}
