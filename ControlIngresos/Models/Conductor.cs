namespace ControlIngresos.Models
{
    public class Conductor
    {
        public int Id { get; set; }
        public string NombreConductor { get; set; } = string.Empty;
        public string Licencia { get; set; } = string.Empty;
        public string Transporte { get; set; } = string.Empty;
    }
}
