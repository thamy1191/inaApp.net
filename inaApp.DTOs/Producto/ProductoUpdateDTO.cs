using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using inaApp.Common.Enums;

namespace inaApp.DTOs.Producto
{
    public class ProductoUpdateDTO
    {
        [Required(ErrorMessage = "El ID es obligatorio")]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El precio es obligatorio")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a cero.")]
        public decimal Precio { get; set; }

        [Required(ErrorMessage = "El stock es obligatorio")]
        [Range(1, int.MaxValue, ErrorMessage = "El stock no puede superar los 500 caractres")]
        public int Stock { get; set; }

        [StringLength(500, ErrorMessage = "La descripcion no se puede superar  los 500 caracteres")]
        public string? Descripcion { get; set; }

        public int CategoriaProductoId { get; set; }

        // ---- Campos nuevos: impuesto y descuento máximo ----
        [Required(ErrorMessage = "El tipo de impuesto es obligatorio.")]
        public Enumeradores.TipoImpuesto TipoImpuesto { get; set; }

        [Range(0, 100, ErrorMessage = "El porcentaje de impuesto debe estar entre 0 y 100.")]
        public decimal PorcentajeImpuesto { get; set; }

        [Range(0, 100, ErrorMessage = "El descuento máximo debe estar entre 0 y 100.")]
        public decimal DescuentoMaximo { get; set; }
    }
}