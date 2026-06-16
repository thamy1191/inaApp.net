using System;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static inaApp.Common.Enums.Enumeradores;

namespace inaApp.Entities
{
    [Microsoft.EntityFrameworkCore.Index (nameof(TipoIdentificacion),nameof (NumeroIdentificacion), IsUnique =true)]
    public class Cliente
    
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public TipoIdentificacion TipoIdentificacion { get; set; }  

        [Required]
        [MaxLength(20)]
        public string NumeroIdentificacion   { get; set; } = string.Empty;  

        [Required]
        [MaxLength(100)]
        public  string Nombre {  get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string PrimerApellido1 { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string?  SegundoApellido { get; set; } 

        [EmailAddress]
        [MaxLength(150)]
        public string? CorreoElectronico { get; set; }

        [Phone]
        [MaxLength(20)]
         public string? Telefono { get; set; }

        public bool Estado { get; set; }
    }
}
