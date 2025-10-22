using AccesoDatos.Modelos;
using GDatos.repositorios;
using Logica.DTOs;
using Logica.Servicios;
using Logica.Util;
using System;
using System.Collections.Generic;
using System.Web.Services;

namespace SOA_RentaAutos.Servicios
{
    [WebService(Namespace = "http://rentaautos.ec/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    [System.Web.Script.Services.ScriptService]
    public class RentaAutosService : WebService
    {
        private readonly VehiculoService _vehiculoService;
        private readonly ClienteService _clienteService;
        private readonly ReservaService _reservaService;
        private readonly PagoFacturaService _pagoFacturaService;

        public RentaAutosService()
        {
            var context = new RentasContext();

            _vehiculoService = new VehiculoService(new VehiculosDatos(context));
            _clienteService = new ClienteService(new ClientesDatos(context));
            _reservaService = new ReservaService(new ReservasDatos(context), new VehiculosDatos(context), new ClientesDatos(context));
            _pagoFacturaService = new PagoFacturaService(new PagosDatos(context), new FacturasDatos(context));
        }

        // ✅ Probar conexión
        [WebMethod(Description = "Verifica que el servicio esté activo.")]
        public string HelloWorld() => "Servicio SOAP activo correctamente.";

        // ✅ Listar vehículos disponibles
        [WebMethod(Description = "Obtiene todos los vehículos disponibles.")]
        public List<VehiculoDto> ListarVehiculosDisponibles()
        {
            return _vehiculoService.ListarDisponiblesAsync().Result;
        }

        // ✅ Registrar cliente
        [WebMethod(Description = "Registra un nuevo cliente.")]
        public string RegistrarCliente(string nombres, string apellidos, string email, string telefono)
        {
            var result = _clienteService.RegistrarClienteAsync(nombres, apellidos, email, telefono).Result;
            return result.IsSuccess ? "Cliente registrado correctamente." : $"Error: {result.Message}";
        }

        // ✅ Registrar reserva (versión segura)
        [WebMethod(Description = "Crea una nueva reserva.")]
        public string RegistrarReserva(string idCliente, string idVehiculo, string fechaInicio, string fechaFin)
        {
            // Validar campos vacíos
            if (string.IsNullOrWhiteSpace(idCliente) || string.IsNullOrWhiteSpace(idVehiculo) ||
                string.IsNullOrWhiteSpace(fechaInicio) || string.IsNullOrWhiteSpace(fechaFin))
                return "Error: Todos los campos son obligatorios.";

            // Conversión segura
            if (!long.TryParse(idCliente, out var clienteId))
                return "Error: El ID del cliente no es válido.";
            if (!long.TryParse(idVehiculo, out var vehiculoId))
                return "Error: El ID del vehículo no es válido.";
            if (!DateTime.TryParse(fechaInicio, out var fInicio))
                return "Error: La fecha de inicio no tiene un formato válido.";
            if (!DateTime.TryParse(fechaFin, out var fFin))
                return "Error: La fecha de fin no tiene un formato válido.";

            var result = _reservaService.CrearReservaAsync(clienteId, vehiculoId, fInicio, fFin).Result;
            return result.IsSuccess ? "Reserva registrada exitosamente." : $"Error: {result.Message}";
        }

        // ✅ Registrar pago y factura (versión segura)
        [WebMethod(Description = "Registra el pago y genera la factura asociada.")]
        public string RegistrarPagoFactura(string idReserva, string monto, string idMetodo, string referencia)
        {
            // Validación
            if (string.IsNullOrWhiteSpace(idReserva) || string.IsNullOrWhiteSpace(monto) || string.IsNullOrWhiteSpace(idMetodo))
                return "Error: Los campos ID de reserva, monto e ID de método son obligatorios.";

            // Conversión segura
            if (!long.TryParse(idReserva, out var reservaId))
                return "Error: El ID de la reserva no es válido.";
            if (!decimal.TryParse(monto, out var montoDecimal))
                return "Error: El monto no es válido.";
            if (!int.TryParse(idMetodo, out var metodoId))
                return "Error: El ID del método de pago no es válido.";

            var req = new PagoFacturaRequest
            {
                IdReserva = reservaId,
                Monto = montoDecimal,
                IdMetodo = metodoId,
                Referencia = referencia
            };

            var result = _pagoFacturaService.RegistrarPagoYFacturaAsync(req).Result;
            return result.IsSuccess ? "Pago y factura generados correctamente." : $"Error: {result.Message}";
        }
    }
}
