using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace inaApp.Entities
{
    public class FacturaDetalle
    {
        public int Id { get; set; }
        public int FacturaId { get; set; }
        public Factura Factura { get; set; } = null!;
        public int ProductoId { get; set; }
        public Producto Producto { get; set; } = null!;
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
        public decimal PorcentajeDescuento { get; set; }
        public decimal DescuentoAplicado { get; set; }

        // ---- Campo nuevo: porcentaje de impuesto usado en esta línea ----
        public decimal PorcentajeImpuesto { get; set; }

        public decimal Impuesto { get; set; }
        public decimal TotalLinea { get; set; }
    }
}