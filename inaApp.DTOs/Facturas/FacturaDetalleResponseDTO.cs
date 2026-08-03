using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace inaApp.DTOs.Facturas
{
    public class FacturaDetalleResponseDTO
    {
        public int Id { get; set; }
        public int ProductoId { get; set; }
        public string ProductoNombre { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
        public decimal PorcentajeDescuento { get; set; }
        public decimal DescuentoAplicado { get; set; }

        // ---- Campo nuevo ----
        public decimal PorcentajeImpuesto { get; set; }

        public decimal Impuesto { get; set; }
        public decimal TotalLinea { get; set; }
    }
}