using inaApp.Common.Enums;

namespace InaApp.ProyectoINAApp.Models.Factura
{
    public class FacturaDetailsViewModel
    {
        public int Id { get; set; }
        public string NumeroFactura { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public string ClienteNombre { get; set; } = string.Empty;
        public bool Estado { get; set; }
        public List<FacturaLineaViewModel> Detalles { get; set; } = new();
        public decimal Subtotal { get; set; }
        public decimal Impuesto { get; set; }
        public decimal Descuento { get; set; }
        public decimal Total { get; set; }

        // ---- Campos nuevos: tipo de documento y relación con Nota de Crédito ----
        public Enumeradores.TipoDocumento TipoDocumento { get; set; }
        public string? NumeroFacturaOrigen { get; set; }
        public string? MotivoNotaCredito { get; set; }
    }
}