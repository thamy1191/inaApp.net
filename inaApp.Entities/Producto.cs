using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static inaApp.Common.Enums.Enumeradores;

namespace inaApp.Entities
{
    public class Producto
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El precio es obligatorio")]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a cero.")]
        public decimal Precio { get; set; }

        [Required(ErrorMessage = "El stock es obligatorio")]
        [Range(1, int.MaxValue, ErrorMessage = "El stock no puede superar los 500 caractres")]
        public int Stock { get; set; }

        [StringLength(500, ErrorMessage = "La descripcion no se puede superar  los 500 caracteres")]
        public string? Descripcion { get; set; }

        [Column(name: "estado")]
        public bool Estado { get; set; } = true;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public int CategoriaProductoId { get; set; }
        public CategoriaProducto? CategoriaProducto { get; set; }

        // ---- Campos nuevos: impuesto y descuento maximo ----

        [Required(ErrorMessage = "El tipo de impuesto es obligatorio.")]
        public TipoImpuesto TipoImpuesto { get; set; } = TipoImpuesto.IVA13;

        [Range(0, 100, ErrorMessage = "El porcentaje de impuesto debe estar entre 0 y 100.")]
        [Column(TypeName = "decimal(5,2)")]
        public decimal PorcentajeImpuesto { get; set; } = 13.00m;

        [Range(0, 100, ErrorMessage = "El descuento máximo debe estar entre 0 y 100.")]
        [Column(TypeName = "decimal(5,2)")]
        public decimal DescuentoMaximo { get; set; } = 0;
    }
}