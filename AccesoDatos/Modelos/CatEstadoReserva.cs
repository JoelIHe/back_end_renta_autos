using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AccesoDatos.Modelos
{
    public partial class CatEstadoReserva
    {
        public CatEstadoReserva()
        {
            Reservas = new HashSet<Reservas>();
        }

        [Key]
        public short IdEstado { get; set; }
        public string Nombre { get; set; }

        public virtual ICollection<Reservas> Reservas { get; set; }
    }
}
