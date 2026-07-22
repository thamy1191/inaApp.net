using System.ComponentModel.DataAnnotations;
using static inaApp.Common.Enums.Enumeradores;

namespace InaApp.ProyectoINAApp.Models.Cliente
    {
        public class ClienteCreateViewModel
        {
            [Display(Name = "Tipo de identificación")]
            [Required(ErrorMessage = "Debe seleccionar un tipo de identificación.")]
            public TipoIdentificacion TipoIdentificacion { get; set; }

            [Display(Name = "Número de identificación")]
            [Required(ErrorMessage = "El número de identificación es obligatorio.")]
            [StringLength(20, ErrorMessage = "El número de identificación no puede superar los 20 caracteres.")]
            public string NumeroIdentificacion { get; set; } = string.Empty;

            [Display(Name = "Nombre")]
            [Required(ErrorMessage = "El nombre es obligatorio.")]
            [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
            public string Nombre { get; set; } = string.Empty;

            [Display(Name = "Primer apellido")]
            [Required(ErrorMessage = "El primer apellido es obligatorio.")]
            [StringLength(50, ErrorMessage = "El primer apellido no puede superar los 50 caracteres.")]
            public string PrimerApellido1 { get; set; } = string.Empty;

            [Display(Name = "Segundo apellido")]
            [StringLength(50, ErrorMessage = "El segundo apellido no puede superar los 50 caracteres.")]
            public string? SegundoApellido { get; set; }

            [Display(Name = "Correo electronico")]
            [EmailAddress(ErrorMessage = "El correo electronico no es valido.")]
            [StringLength(150, ErrorMessage = "El correo no puede superar los 150 caracteres.")]
            public string? CorreoElectronico { get; set; }

            [Display(Name = "Telefono")]
            [Phone(ErrorMessage = "El telefono no es valido.")]
            [StringLength(20, ErrorMessage = "El telefono no puede superar los 20 caracteres.")]
            public string? Telefono { get; set; }
        }
    }

