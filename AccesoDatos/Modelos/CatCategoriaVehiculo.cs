using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AccesoDatos.Modelos
{
    public partial class CatCategoriaVehiculo
    {
        public CatCategoriaVehiculo()
        {
            Tarifas = new HashSet<Tarifas>();
            Vehiculos = new HashSet<Vehiculos>();
        }

        [Key]
        public short IdCategoria { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }

        public virtual ICollection<Tarifas> Tarifas { get; set; }
        public virtual ICollection<Vehiculos> Vehiculos { get; set; }
    }
}
