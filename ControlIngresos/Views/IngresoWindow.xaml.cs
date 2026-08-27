using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using ControlIngresos.Data;
using ControlIngresos.Models;

namespace ControlIngresos.Views
{
    public partial class IngresoWindow : Window
    {
        public IngresoWindow()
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
            DateTime fechaHora = fecha.Date + hora;

            var ingreso = new Ingreso
            {
                Id = Repositorio.SiguienteIdIngreso(),
                TipoDocumento = (CmbTipoDocumento.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? string.Empty,
                NumeroDocumento = TxtNumeroDocumento.Text.Trim(),
                Placa = TxtPlaca.Text.Trim().ToUpper(),
                Turno = (CmbTurno.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? string.Empty,
                NombreConductor = TxtNombreConductor.Text.Trim(),
                NombreCliente = TxtNombreCliente.Text.Trim(),
                FechaHora = fechaHora,
                PesoIngreso = double.Parse(TxtPesoIngreso.Text.Trim(), CultureInfo.InvariantCulture)
            };

            Repositorio.Ingresos.Add(ingreso);
            MessageBox.Show("Ingreso registrado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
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
            if (!double.TryParse(TxtPesoIngreso.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out _))
            {
                mensaje = "El peso de ingreso debe ser numérico.";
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
            TxtPesoIngreso.Clear();
        }

        private void BtnCerrar_Click(object sender, RoutedEventArgs e) => Close();
    }
}
