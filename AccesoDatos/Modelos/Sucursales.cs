using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AccesoDatos.Modelos
{
    [Table("sucursales")]
    public partial class Sucursales
    {
        public Sucursales()
        {
            ReservasIdSucursalDevolucionNavigation = new HashSet<Reservas>();
            ReservasIdSucursalRetiroNavigation = new HashSet<Reservas>();
            Vehiculos = new HashSet<Vehiculos>();
        }

        [Key]
        [Column("id_sucursal")]
        public short IdSucursal { get; set; }

        [Column("nombre")]
        public string Nombre { get; set; }

        [Column("direccion")]
        public string Direccion { get; set; }

        [Column("ciudad")]
        public string Ciudad { get; set; }

        [Column("telefono")]
        public string Telefono { get; set; }

        [Column("activo")]
        public bool? Activo { get; set; }

        // 🔗 Relaciones
        public virtual ICollection<Reservas> ReservasIdSucursalDevolucionNavigation { get; set; }
        public virtual ICollection<Reservas> ReservasIdSucursalRetiroNavigation { get; set; }
        public virtual ICollection<Vehiculos> Vehiculos { get; set; }
    }
}
