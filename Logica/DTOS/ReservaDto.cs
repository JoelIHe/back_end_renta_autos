using System;

namespace Logica.DTOs
{
    public class CrearReservaRequest
    {
        public long IdCliente { get; set; }
        public short IdSucursalRetiro { get; set; }
        public short IdSucursalDevolucion { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public decimal PrecioDiaAcordado { get; set; }
        public long? IdVehiculo { get; set; } // opcional (asignas luego)
        public string Observaciones { get; set; }
    }

    public class ReservaSimpleDto
    {
        public long IdReserva { get; set; }
        public string Codigo { get; set; }
        public string Estado { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public decimal TotalEstimado { get; set; }
    }
}
