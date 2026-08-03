using inaApp.Common.Enums;

namespace InaApp.ProyectoINAApp.Models.Factura
{
    public class FacturaIndexViewModel
    {
        public int Id { get; set; }
        public string NumeroFactura { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public string ClienteNombre { get; set; } = string.Empty;
        public decimal Subtotal { get; set; }
        public decimal Impuesto { get; set; }
        public decimal Descuento { get; set; }
        public decimal Total { get; set; }
        public bool Estado { get; set; }

        // ---- Campo nuevo ----
        public Enumeradores.TipoDocumento TipoDocumento { get; set; }
    }
}