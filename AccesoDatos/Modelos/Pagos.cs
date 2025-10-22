using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AccesoDatos.Modelos
{
    public partial class Pagos
    {
        [Key]
        public long IdPago { get; set; }
        public long IdReserva { get; set; }
        public short IdMetodo { get; set; }
        public short IdEstadoPago { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechaPago { get; set; }
        public string Referencia { get; set; }

        public virtual CatEstadoPago IdEstadoPagoNavigation { get; set; }
        public virtual CatMetodoPago IdMetodoNavigation { get; set; }
        public virtual Reservas IdReservaNavigation { get; set; }
        public virtual Facturas Facturas { get; set; }
    }
}
