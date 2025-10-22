using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AccesoDatos.Modelos
{
    public partial class Inspecciones
    {
        [Key]
        public long IdInspeccion { get; set; }
        public long IdReserva { get; set; }
        public string Tipo { get; set; }
        public DateTime Fecha { get; set; }
        public short CombustiblePct { get; set; }
        public int Km { get; set; }
        public string Danos { get; set; }

        public virtual Reservas IdReservaNavigation { get; set; }
    }
}
