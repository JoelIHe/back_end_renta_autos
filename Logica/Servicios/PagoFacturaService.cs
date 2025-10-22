using System;
using System.Threading.Tasks;
using GDatos.repositorios;
using AccesoDatos.Modelos;
using Logica.DTOs;
using Logica.Util;

namespace Logica.Servicios
{
    public class PagoFacturaService
    {
        private readonly PagosDatos _pagos;
        private readonly FacturasDatos _facturas;

        public PagoFacturaService(PagosDatos pagos, FacturasDatos facturas)
        {
            _pagos = pagos;
            _facturas = facturas;
        }

        // ✅ Método que registra el pago y genera la factura
        public async Task<Result<bool>> RegistrarPagoYFacturaAsync(PagoFacturaRequest req)
        {
            try
            {
                // 1️⃣ Registrar pago
                var pago = new Pagos
                {
                    IdReserva = (int)req.IdReserva,
                    Monto = req.Monto,
                    FechaPago = DateTime.Now,
                    IdMetodo = (short)req.IdMetodo,
                    Referencia = req.Referencia
                };

                await _pagos.CrearAsync(pago);

                // 2️⃣ Crear factura
                var subtotal = Math.Round(pago.Monto / 1.12m, 2);
                var iva = Math.Round(pago.Monto - subtotal, 2);

                var factura = new Facturas
                {
                    NumeroFactura = Guid.NewGuid().ToString().Substring(0, 8),
                    FechaEmision = DateTime.Now,
                    Subtotal = subtotal,
                    Iva = iva,
                    Total = pago.Monto,
                    IdPago = pago.IdPago
                };

                await _facturas.CrearAsync(factura);

                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Fail($"Error al registrar pago y factura: {ex.Message}");
            }
        }
    }
}
