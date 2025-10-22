using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AccesoDatos.Modelos
{
    public partial class ConductoresAdicionales
    {
        [Key]
        public long IdConductor { get; set; }
        public long IdReserva { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string DocumentoNumero { get; set; }
        public string Telefono { get; set; }

        public virtual Reservas IdReservaNavigation { get; set; }
    }
}
