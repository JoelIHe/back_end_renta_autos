using System;
using System.Threading.Tasks;
using GDatos.repositorios;
using AccesoDatos.Modelos;
using Logica.Util;

namespace Logica.Servicios
{
    public class ReservaService
    {
        private readonly ReservasDatos _reservas;
        private readonly VehiculosDatos _vehiculos;
        private readonly ClientesDatos _clientes;

        public ReservaService(ReservasDatos reservas, VehiculosDatos vehiculos, ClientesDatos clientes)
        {
            _reservas = reservas;
            _vehiculos = vehiculos;
            _clientes = clientes;
        }

        // ✅ Método para crear una nueva reserva
        public async Task<Result<bool>> CrearReservaAsync(long idCliente, long idVehiculo, DateTime fechaInicio, DateTime fechaFin)
        {
            try
            {
                // Validar cliente
                var cliente = await _clientes.ObtenerPorIdAsync((int)idCliente);
                if (cliente == null)
                    return Result<bool>.Fail("Cliente no encontrado.");

                // Validar vehículo
                var vehiculo = await _vehiculos.ObtenerPorIdAsync((int)idVehiculo);
                if (vehiculo == null)
                    return Result<bool>.Fail("Vehículo no encontrado.");

                // Validar disponibilidad
                if (vehiculo.Disponible == false)
                    return Result<bool>.Fail("El vehículo no está disponible para reserva.");

                // Crear nueva reserva
                var nueva = new Reservas
                {
                    IdCliente = (int)idCliente,
                    IdVehiculo = (int)idVehiculo,
                    FechaInicio = fechaInicio,
                    FechaFin = fechaFin,
                    Codigo = Guid.NewGuid().ToString().Substring(0, 8),
                    IdEstadoReserva = 1 // Estado inicial
                };

                await _reservas.CrearAsync(nueva);

                // Marcar vehículo como no disponible
                await _vehiculos.CambiarDisponibilidadAsync((int)idVehiculo, false);

                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Fail($"Error al crear la reserva: {ex.Message}");
            }
        }
    }
}
