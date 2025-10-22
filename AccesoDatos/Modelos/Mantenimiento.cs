using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AccesoDatos.Modelos
{
    public partial class Mantenimiento
    {
        [Key]
        public long IdMantenimiento { get; set; }
        public long IdVehiculo { get; set; }
        public string Tipo { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Costo { get; set; }
        public string Detalle { get; set; }

        public virtual Vehiculos IdVehiculoNavigation { get; set; }
    }
}
