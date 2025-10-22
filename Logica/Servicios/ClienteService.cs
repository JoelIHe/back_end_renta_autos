using System.Threading.Tasks;
using GDatos.repositorios;
using Logica.DTOs;
using Logica.Util;
using AccesoDatos.Modelos;

namespace Logica.Servicios
{
    public class ClienteService
    {
        private readonly ClientesDatos _clientes;

        public ClienteService(ClientesDatos clientes)
        {
            _clientes = clientes;
        }

        // ✅ Método para registrar cliente
        public async Task<Result<bool>> RegistrarClienteAsync(string nombres, string apellidos, string email, string telefono)
        {
            // Validación sencilla
            if (string.IsNullOrWhiteSpace(nombres) || string.IsNullOrWhiteSpace(email))
                return Result<bool>.Fail("El nombre y el correo son obligatorios.");

            // Crear el nuevo objeto cliente
            var nuevo = new Clientes
            {
                Nombres = nombres,
                Apellidos = apellidos,
                Email = email,
                Telefono = telefono
            };

            // Guardar en base de datos
            await _clientes.CrearAsync(nuevo);

            return Result<bool>.Success(true, "Cliente registrado correctamente.");
        }
    }
}
