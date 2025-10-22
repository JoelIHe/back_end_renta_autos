using System;
using System.Data.Entity;

namespace AccesoDatos.Modelos
{
    public partial class RentasContext : DbContext
    {
        // Constructor: conecta con la cadena definida en App.config
        public RentasContext()
            : base("name=ConexionRentasAutos")
        {
        }

        // Tablas (DbSet)
        public virtual DbSet<CatCategoriaVehiculo> CatCategoriaVehiculo { get; set; }
        public virtual DbSet<CatEstadoPago> CatEstadoPago { get; set; }
        public virtual DbSet<CatEstadoReserva> CatEstadoReserva { get; set; }
        public virtual DbSet<CatMetodoPago> CatMetodoPago { get; set; }
        public virtual DbSet<Clientes> Clientes { get; set; }
        public virtual DbSet<ConductoresAdicionales> ConductoresAdicionales { get; set; }
        public virtual DbSet<Facturas> Facturas { get; set; }
        public virtual DbSet<Inspecciones> Inspecciones { get; set; }
        public virtual DbSet<Mantenimiento> Mantenimiento { get; set; }
        public virtual DbSet<Marcas> Marcas { get; set; }
        public virtual DbSet<Modelos> Modelos { get; set; }
        public virtual DbSet<Pagos> Pagos { get; set; }
        public virtual DbSet<Reservas> Reservas { get; set; }
        public virtual DbSet<Sucursales> Sucursales { get; set; }
        public virtual DbSet<Tarifas> Tarifas { get; set; }
        public virtual DbSet<Vehiculos> Vehiculos { get; set; }
        public virtual DbSet<VwFacturasDetalle> VwFacturasDetalle { get; set; }
        public virtual DbSet<VwReservasDetalle> VwReservasDetalle { get; set; }

        // Configuración del modelo (relaciones y restricciones)
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // ✅ Definir el esquema por defecto
            modelBuilder.HasDefaultSchema("rentas");

            // ==============================
            // 🔧 Ajustar nombres de tablas reales en PostgreSQL (en minúsculas)
            // ==============================
            modelBuilder.Entity<Vehiculos>().ToTable("vehiculos");
            modelBuilder.Entity<Clientes>().ToTable("clientes");
            modelBuilder.Entity<Reservas>().ToTable("reservas");
            modelBuilder.Entity<Pagos>().ToTable("pagos");
            modelBuilder.Entity<Facturas>().ToTable("facturas");
            modelBuilder.Entity<Modelos>().ToTable("modelos");
            modelBuilder.Entity<Marcas>().ToTable("marcas");
            modelBuilder.Entity<Sucursales>().ToTable("sucursales");
            modelBuilder.Entity<Tarifas>().ToTable("tarifas");
            modelBuilder.Entity<CatCategoriaVehiculo>().ToTable("cat_categoria_vehiculo");
            modelBuilder.Entity<CatEstadoPago>().ToTable("cat_estado_pago");
            modelBuilder.Entity<CatEstadoReserva>().ToTable("cat_estado_reserva");
            modelBuilder.Entity<CatMetodoPago>().ToTable("cat_metodo_pago");
            modelBuilder.Entity<ConductoresAdicionales>().ToTable("conductores_adicionales");
            modelBuilder.Entity<Mantenimiento>().ToTable("mantenimiento");
            modelBuilder.Entity<Inspecciones>().ToTable("inspecciones");

            // Vistas
            modelBuilder.Entity<VwReservasDetalle>().ToTable("vw_reservas_detalle");
            modelBuilder.Entity<VwFacturasDetalle>().ToTable("vw_facturas_detalle");

            // ==============================
            // CONFIGURACIÓN OPCIONAL DE TABLAS
            // ==============================
            modelBuilder.Entity<Clientes>()
                .ToTable("clientes")
                .Property(c => c.Nombres)
                .IsRequired()
                .HasMaxLength(80);

            modelBuilder.Entity<Clientes>()
                .Property(c => c.Apellidos)
                .IsRequired()
                .HasMaxLength(80);

            modelBuilder.Entity<Clientes>()
                .Property(c => c.Email)
                .IsRequired()
                .HasMaxLength(120);

            // ==============================
            // 🔗 RELACIÓN FACTURA ↔ PAGO
            // ==============================
            modelBuilder.Entity<Facturas>()
            .HasRequired(f => f.IdPagoNavigation)
            .WithOptional(p => p.Facturas)
            .WillCascadeOnDelete(false);



            // ⚙️ Si tus nombres de propiedades son distintos, asegúrate que existan:
            // Facturas tiene: public virtual Pagos Pago { get; set; }
            // Pagos tiene: public virtual Facturas Factura { get; set; }

            base.OnModelCreating(modelBuilder);
        }
    }
}
