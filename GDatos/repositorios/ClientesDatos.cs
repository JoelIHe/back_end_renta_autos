using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Data.Entity;
using AccesoDatos.Modelos;

namespace GDatos.repositorios
{
    public class ClientesDatos
    {
        private readonly RentasContext _context;

        public ClientesDatos(RentasContext context)
        {
            _context = context;
        }

        // ✅ Listar todos los clientes
        public async Task<List<Clientes>> ListarAsync()
        {
            return await _context.Clientes.OrderBy(c => c.Nombres).ToListAsync();
        }

        // ✅ Buscar cliente por ID
        public async Task<Clientes> ObtenerPorIdAsync(int id)
        {
            return await _context.Clientes.FindAsync(id);
        }

        // ✅ Agregar nuevo cliente
        public async Task CrearAsync(Clientes cliente)
        {
            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();
        }

        // ✅ Actualizar cliente existente (EF6)
        public async Task ActualizarAsync(Clientes cliente)
        {
            _context.Entry(cliente).State = System.Data.Entity.EntityState.Modified;
            await _context.SaveChangesAsync();
        }


        // ✅ Eliminar cliente por ID
        public async Task EliminarAsync(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente != null)
            {
                _context.Clientes.Remove(cliente);
                await _context.SaveChangesAsync();
            }
        }

        // ✅ Verificar si existe un cliente (para capa lógica)
        public async Task<bool> ExisteAsync(long idCliente)
        {
            return await _context.Clientes.AnyAsync(c => c.IdCliente == idCliente);
        }
    }
}
