using System.ComponentModel.DataAnnotations;

namespace InaApp.ProyectoINAApp.Models.Factura
{
    public class NotaCreditoCreateViewModel
    {
        public int FacturaOrigenId { get; set; }
        public string NumeroFacturaOrigen { get; set; } = string.Empty;
        public string ClienteNombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe indicar el motivo de la Nota de Crédito.")]
        [StringLength(300, ErrorMessage = "El motivo no puede superar los 300 caracteres.")]
        public string Motivo { get; set; } = string.Empty;

        public List<NotaCreditoLineaViewModel> Lineas { get; set; } = new();
    }

    public class NotaCreditoLineaViewModel
    {
        public int ProductoId { get; set; }
        public string ProductoNombre { get; set; } = string.Empty;
        public int CantidadFacturada { get; set; }
        public int CantidadAAcreditar { get; set; } = 0;
    }
}