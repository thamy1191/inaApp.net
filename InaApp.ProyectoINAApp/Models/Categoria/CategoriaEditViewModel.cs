using System.ComponentModel.DataAnnotations;

namespace InaApp.ProyectoINAApp.Models.Categoria
{
    public class CategoriaEditViewModel
    {



        [Required]
        public int Id { get; set; }

        [Display(Name = "Nombre de la categoría")]
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [Display(Name = "Descripción")]
        [StringLength(500, ErrorMessage = "La descripción no puede superar los 500 caracteres.")]
        public string? Descripcion { get; set; }

        [Display(Name = "Activo")]
        public bool Estado { get; set; }
    }
}

