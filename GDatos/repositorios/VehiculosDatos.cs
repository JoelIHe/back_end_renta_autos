using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Data.Entity;
using AccesoDatos.Modelos;

namespace GDatos.repositorios
{
    public class VehiculosDatos
    {
        private readonly RentasContext _context;

        public VehiculosDatos(RentasContext context)
        {
            _context = context;
        }

        // ✅ Listar todos los vehículos disponibles
        public async Task<List<Vehiculos>> ListarDisponiblesAsync()
        {
            var sql = @"
        SELECT 
            id_vehiculo AS ""IdVehiculo"",
            id_modelo AS ""IdModelo"",
            id_categoria AS ""IdCategoria"",
            id_sucursal_actual AS ""IdSucursalActual"",
            placa AS ""Placa"",
            vin AS ""Vin"",
            anio AS ""Anio"",
            color AS ""Color"",
            km_actual AS ""KmActual"",
            precio_dia AS ""PrecioDia"",
            disponible AS ""Disponible"",
            activo AS ""Activo""
        FROM rentas.vehiculos
        WHERE disponible = TRUE AND activo = TRUE;
    ";

            var vehiculos = await _context.Database.SqlQuery<Vehiculos>(sql).ToListAsync();
            return vehiculos;
        }


        // ✅ Buscar vehículo por ID
        public async Task<Vehiculos> ObtenerPorIdAsync(int id)
        {
            return await _context.Vehiculos
                .Include(v => v.IdModeloNavigation)
                .Include(v => v.IdModeloNavigation.IdMarcaNavigation)
                .FirstOrDefaultAsync(v => v.IdVehiculo == id);
        }

        // ✅ Actualizar un vehículo
        public async Task ActualizarAsync(Vehiculos vehiculo)
        {
            // EF6 no usa Update(), se marca como Modificado
            _context.Entry(vehiculo).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        // ✅ Cambiar disponibilidad
        public async Task<bool> CambiarDisponibilidadAsync(int id, bool disponible)
        {
            var vehiculo = await _context.Vehiculos.FindAsync(id);
            if (vehiculo != null)
            {
                vehiculo.Disponible = disponible;
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}
