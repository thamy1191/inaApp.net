using inaApp.Common.Enums;

namespace InaApp.ProyectoINAApp.Models.Producto
{
    public class ProductoIndexViewModel
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string? Descripcion { get; set; }

        // ---- Campos nuevos: impuesto y descuento máximo ----
        public Enumeradores.TipoImpuesto TipoImpuesto { get; set; }
        public decimal PorcentajeImpuesto { get; set; }
        public decimal DescuentoMaximo { get; set; }
    }
}