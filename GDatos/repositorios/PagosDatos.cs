using System.Threading.Tasks;
using AccesoDatos.Modelos;

namespace GDatos.repositorios
{
    public class PagosDatos
    {
        private readonly RentasContext _context;

        public PagosDatos(RentasContext context)
        {
            _context = context;
        }

        // ✅ Registrar un pago
        public async Task RegistrarPagoAsync(Pagos pago)
        {
            _context.Pagos.Add(pago);
            await _context.SaveChangesAsync();
        }

        public async Task CrearAsync(Pagos pago)
        {
            _context.Pagos.Add(pago);
            await _context.SaveChangesAsync();
        }
    }
}
