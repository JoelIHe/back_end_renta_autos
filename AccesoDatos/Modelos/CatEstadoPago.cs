using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AccesoDatos.Modelos
{
    public partial class CatEstadoPago
    {
        public CatEstadoPago()
        {
            Pagos = new HashSet<Pagos>();
        }

        [Key]
        public short IdEstadoPago { get; set; }
        public string Nombre { get; set; }

        public virtual ICollection<Pagos> Pagos { get; set; }
    }
}
