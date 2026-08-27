using System;

namespace ControlIngresos.Models
{
    public class Ingreso
    {
        public int Id { get; set; }
        public string TipoDocumento { get; set; } = string.Empty;
        public string NumeroDocumento { get; set; } = string.Empty;
        public string Placa { get; set; } = string.Empty;
        public string Turno { get; set; } = string.Empty;
        public string NombreConductor { get; set; } = string.Empty;
        public string NombreCliente { get; set; } = string.Empty;
        public DateTime FechaHora { get; set; }
        public double PesoIngreso { get; set; }
        public string Producto { get; set; } = string.Empty;
        public string Transporte { get; set; } = string.Empty;
    }
}
