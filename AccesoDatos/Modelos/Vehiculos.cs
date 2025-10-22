using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AccesoDatos.Modelos
{
    [Table("vehiculos")]
    public partial class Vehiculos
    {
        public Vehiculos()
        {
            Mantenimiento = new HashSet<Mantenimiento>();
            Reservas = new HashSet<Reservas>();
        }

        [Key]
        [Column("id_vehiculo")]
        public long IdVehiculo { get; set; }

        [Column("id_modelo")]
        public short IdModelo { get; set; }

        [Column("id_categoria")]
        public short IdCategoria { get; set; }

        [Column("id_sucursal_actual")]
        public short IdSucursalActual { get; set; }

        [Column("placa")]
        public string Placa { get; set; }

        [Column("vin")]
        public string Vin { get; set; }

        [Column("anio")]
        public int Anio { get; set; }

        [Column("color")]
        public string Color { get; set; }

        [Column("km_actual")]
        public int KmActual { get; set; }

        [Column("precio_dia")]
        public decimal PrecioDia { get; set; }

        [Column("disponible")]
        public bool? Disponible { get; set; }

        [Column("activo")]
        public bool? Activo { get; set; }

        // 🔗 Relaciones (con ForeignKey explícito)
        [ForeignKey("IdCategoria")]
        public virtual CatCategoriaVehiculo IdCategoriaNavigation { get; set; }

        [ForeignKey("IdModelo")]
        public virtual Modelos IdModeloNavigation { get; set; }

        [ForeignKey("IdSucursalActual")]
        public virtual Sucursales IdSucursalActualNavigation { get; set; }

        public virtual ICollection<Mantenimiento> Mantenimiento { get; set; }
        public virtual ICollection<Reservas> Reservas { get; set; }
    }
}
