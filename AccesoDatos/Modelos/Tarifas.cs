using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AccesoDatos.Modelos
{
    public partial class Tarifas
    {
        [Key]
        public long IdTarifa { get; set; }
        public short IdCategoria { get; set; }
        public decimal PrecioDia { get; set; }
        public DateTime VigenteDesde { get; set; }
        public DateTime? VigenteHasta { get; set; }

        public virtual CatCategoriaVehiculo IdCategoriaNavigation { get; set; }
    }
}
