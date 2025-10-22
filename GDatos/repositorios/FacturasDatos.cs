using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Data.Entity;
using AccesoDatos.Modelos;

namespace GDatos.repositorios
{
    public class FacturasDatos
    {
        private readonly RentasContext _context;

        public FacturasDatos(RentasContext context)
        {
            _context = context;
        }

        // ✅ Obtener factura por número
        public async Task<Facturas> ObtenerPorNumeroAsync(string numero)
        {
            // ⚠ En EF6 no existe ThenInclude, se deben encadenar los Include
            return await _context.Facturas
                .Include(f => f.IdPagoNavigation)
                .Include(f => f.IdPagoNavigation.IdReservaNavigation)
                .FirstOrDefaultAsync(f => f.NumeroFactura == numero);
        }

        // ✅ Listar vista con detalles de facturas
        public async Task<List<VwFacturasDetalle>> ListarDetallesAsync()
        {
            return await _context.VwFacturasDetalle
                .OrderByDescending(f => f.FechaEmision)
                .ToListAsync();
        }

        // ✅ Crear nueva factura
        public async Task CrearAsync(Facturas factura)
        {
            _context.Facturas.Add(factura);
            await _context.SaveChangesAsync();
        }
    }
}
