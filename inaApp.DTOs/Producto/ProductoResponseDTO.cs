using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using inaApp.Common.Enums;

namespace inaApp.DTOs.Producto
{
    public class ProductoResponseDTO
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string? Descripcion { get; set; }
        public int CategoriaProductoId { get; set; }
        public string? CategoriaProductoNombre { get; set; }

        // ---- Campos nuevos: impuesto y descuento máximo ----
        public Enumeradores.TipoImpuesto TipoImpuesto { get; set; }
        public decimal PorcentajeImpuesto { get; set; }
        public decimal DescuentoMaximo { get; set; }
    }
}