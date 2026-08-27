namespace ControlIngresos.Models
{
    public class Camion
    {
        public int Id { get; set; }
        public string Placa { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public double CapacidadTn { get; set; }
    }
}
