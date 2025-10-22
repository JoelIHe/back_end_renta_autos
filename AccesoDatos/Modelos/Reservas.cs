using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AccesoDatos.Modelos
{
    public partial class Reservas
    {
        public Reservas()
        {
            ConductoresAdicionales = new HashSet<ConductoresAdicionales>();
            Inspecciones = new HashSet<Inspecciones>();
            Pagos = new HashSet<Pagos>();
        }

        [Key]
        public long IdReserva { get; set; }
        public string Codigo { get; set; }
        public long IdCliente { get; set; }
        public short IdSucursalRetiro { get; set; }
        public short IdSucursalDevolucion { get; set; }
        public short IdEstadoReserva { get; set; }
        public long? IdVehiculo { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public decimal PrecioDiaAcordado { get; set; }
        public decimal? TotalEstimado { get; set; }
        public string Observaciones { get; set; }

        public virtual Clientes IdClienteNavigation { get; set; }
        public virtual CatEstadoReserva IdEstadoReservaNavigation { get; set; }
        public virtual Sucursales IdSucursalDevolucionNavigation { get; set; }
        public virtual Sucursales IdSucursalRetiroNavigation { get; set; }
        public virtual Vehiculos IdVehiculoNavigation { get; set; }
        public virtual ICollection<ConductoresAdicionales> ConductoresAdicionales { get; set; }
        public virtual ICollection<Inspecciones> Inspecciones { get; set; }
        public virtual ICollection<Pagos> Pagos { get; set; }
    }
}
