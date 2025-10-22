using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AccesoDatos.Modelos
{
    public partial class VwFacturasDetalle
    {
        [Key]
        public long? IdFactura { get; set; }
        public string NumeroFactura { get; set; }
        public DateTime? FechaEmision { get; set; }
        public decimal? Subtotal { get; set; }
        public decimal? Iva { get; set; }
        public decimal? Total { get; set; }
        public decimal? Monto { get; set; }
        public DateTime? FechaPago { get; set; }
        public string MetodoPago { get; set; }
        public string EstadoPago { get; set; }
        public string ReservaCodigo { get; set; }
        public string Cliente { get; set; }
    }
}
