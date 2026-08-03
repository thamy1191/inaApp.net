using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using inaApp.Common.Enums;

namespace inaApp.DTOs.Facturas
{
    public class FacturaResponseDTO
    {
        public int Id { get; set; }
        public string NumeroFactura { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public int ClienteId { get; set; }
        public string ClienteNombre { get; set; } = string.Empty;
        public decimal Subtotal { get; set; }
        public decimal Impuesto { get; set; }
        public decimal Descuento { get; set; }
        public decimal Total { get; set; }
        public bool Estado { get; set; }
        public List<FacturaDetalleResponseDTO> Detalles { get; set; } = new();

        public Enumeradores.TipoDocumento TipoDocumento { get; set; }
        public int? FacturaOrigenId { get; set; }
        public string? NumeroFacturaOrigen { get; set; }
        public string? MotivoNotaCredito { get; set; }

        // ---- Campo nuevo ----
        public Enumeradores.TipoDocumento? TipoDocumentoOrigen { get; set; }
    }
}