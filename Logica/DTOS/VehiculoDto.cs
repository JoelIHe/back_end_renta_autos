namespace Logica.DTOs
{
    public class VehiculoDto
    {
        public long IdVehiculo { get; set; }
        public string Placa { get; set; }
        public string Modelo { get; set; }
        public string Marca { get; set; }
        public int Anio { get; set; }
        public decimal PrecioDia { get; set; }
        public bool Disponible { get; set; }
    }
}
