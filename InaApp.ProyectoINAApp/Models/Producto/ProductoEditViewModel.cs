using System.ComponentModel.DataAnnotations;
using inaApp.Common.Enums;

namespace InaApp.ProyectoINAApp.Models.Producto
{
    public class ProductoEditViewModel
    {
        [Required(ErrorMessage = "El ID es obligatorio")]
        public int Id { get; set; }

        [Display(Name = "Nombre del producto ")]
        [Required(ErrorMessage = "Nombre del producto es obligatorio")]
        [StringLength(100, ErrorMessage = "Elnombre del producto no puede ser mas 100 caracteres")]
        public string? Nombre { get; set; } = string.Empty;

        [Display(Name = "precio  del producto ")]
        [Required(ErrorMessage = "precio del producto es obligatorio")]
        [Range(0.01, 10000.00, ErrorMessage = "El precio  del producto debe ser entre 0.01 y 10000.00")]
        [DataType(DataType.Currency)]
        public decimal Precio { get; set; } = 0;

        [Display(Name = "stock del producto ")]
        [Required(ErrorMessage = "El stock del producto es obligatorio")]
        [Range(0, 10000, ErrorMessage = "El Stock  del producto debe ser entre 0 y 10000")]
        public int Stock { get; set; } = 0;

        [Display(Name = "descripcion del producto ")]
        [StringLength(500, ErrorMessage = "Elnombre del producto no puede ser mas 500 caracteres")]
        public string? Descripcion { get; set; }

        [Display(Name = "Categoría")]
        [Required(ErrorMessage = "Debe seleccionar una categoría.")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una categoría válida.")]
        public int CategoriaProductoId { get; set; }

        // ---- Campos nuevos: impuesto y descuento máximo ----
        [Display(Name = "Tipo de impuesto")]
        [Required(ErrorMessage = "El tipo de impuesto es obligatorio.")]
        public Enumeradores.TipoImpuesto TipoImpuesto { get; set; }

        [Display(Name = "Porcentaje de impuesto")]
        [Range(0, 100, ErrorMessage = "El porcentaje de impuesto debe estar entre 0 y 100.")]
        public decimal PorcentajeImpuesto { get; set; }

        [Display(Name = "Descuento máximo permitido")]
        [Range(0, 100, ErrorMessage = "El descuento máximo debe estar entre 0 y 100.")]
        public decimal DescuentoMaximo { get; set; }
    }
}