using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AccesoDatos.Modelos
{
    public partial class VwReservasDetalle
    {
        [Key]
        public long? IdReserva { get; set; }
        public string Codigo { get; set; }
        public string Cliente { get; set; }
        public string Modelo { get; set; }
        public string Marca { get; set; }
        public string Placa { get; set; }
        public string EstadoReserva { get; set; }
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public decimal? PrecioDiaAcordado { get; set; }
        public decimal? TotalEstimado { get; set; }
    }
}
