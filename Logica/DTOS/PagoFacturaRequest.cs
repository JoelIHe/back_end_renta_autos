namespace Logica.DTOs
{
    public class PagoFacturaRequest
    {
        public long IdReserva { get; set; }
        public decimal Monto { get; set; }
        public int IdMetodo { get; set; }
        public string Referencia { get; set; }
    }
}
