using System;

namespace Logica.DTOs
{
    public class RegistrarPagoRequest
    {
        public long IdReserva { get; set; }
        public short IdMetodo { get; set; }
        public decimal Monto { get; set; }
        public string Referencia { get; set; }
    }

}
