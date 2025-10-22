using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AccesoDatos.Modelos
{
    public partial class CatMetodoPago
    {
        public CatMetodoPago()
        {
            Pagos = new HashSet<Pagos>();
        }

        [Key]
        public short IdMetodo { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }

        public virtual ICollection<Pagos> Pagos { get; set; }
    }
}
