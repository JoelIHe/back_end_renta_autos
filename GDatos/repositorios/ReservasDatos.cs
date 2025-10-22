using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Data.Entity;
using AccesoDatos.Modelos;

namespace GDatos.repositorios
{
    public class ReservasDatos
    {
        private readonly RentasContext _context;

        public ReservasDatos(RentasContext context)
        {
            _context = context;
        }

        // ✅ Listar todas las reservas con detalles (vista)
        public async Task<List<VwReservasDetalle>> ListarDetallesAsync()
        {
            return await _context.VwReservasDetalle
                .OrderByDescending(r => r.FechaInicio)
                .ToListAsync();
        }

        // ✅ Crear nueva reserva
        public async Task CrearAsync(Reservas reserva)
        {
            _context.Reservas.Add(reserva);
            await _context.SaveChangesAsync();
        }

        // ✅ Cambiar estado de reserva
        public async Task CambiarEstadoAsync(int idReserva, int idEstado)
        {
            var reserva = await _context.Reservas.FindAsync(idReserva);
            if (reserva != null)
            {
                reserva.IdEstadoReserva = (short)idEstado;  // 👈 Conversión explícita
                await _context.SaveChangesAsync();
            }
        }
    }
}
