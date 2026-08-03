
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InaApp.ProyectoINAApp.Models.Factura
{
    public class FacturaCreateViewModel
    {
        public int ClienteId { get; set; }
        public IEnumerable<SelectListItem> Clientes { get; set; } = new List<SelectListItem>();

        public int ProductoId { get; set; }
        public IEnumerable<SelectListItem> Productos { get; set; } = new List<SelectListItem>();

        public int Cantidad { get; set; }

        public List<FacturaLineaViewModel> Detalles { get; set; } = new();

        public decimal Subtotal { get; set; }
        public decimal Impuesto { get; set; }
        public decimal Descuento { get; set; }
        public decimal Total { get; set; }
    }
}