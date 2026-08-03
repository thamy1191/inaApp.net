using inaApp.Common.Enums;

namespace inaApp.Entities
{
    public class Factura
    {
        public int Id { get; set; }
        public string NumeroFactura { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; } = null!;
        public decimal Subtotal { get; set; }
        public decimal Impuesto { get; set; }
        public decimal Descuento { get; set; }
        public decimal Total { get; set; }
        public bool Estado { get; set; } = true;
        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public Enumeradores.TipoDocumento TipoDocumento { get; set; } = Enumeradores.TipoDocumento.FacturaElectronica;

        public int? FacturaOrigenId { get; set; }
        public Factura? FacturaOrigen { get; set; }
        public string? MotivoNotaCredito { get; set; }

        // ---- Campo nuevo: tipo de documento original (explícito, punto 12) ----
        public Enumeradores.TipoDocumento? TipoDocumentoOrigen { get; set; }

        public List<FacturaDetalle> Detalles { get; set; } = new();
    }
}