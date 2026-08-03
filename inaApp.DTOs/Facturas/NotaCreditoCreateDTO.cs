using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inaApp.DTOs.Facturas
{
    public class NotaCreditoCreateDTO
    {
        public int FacturaOrigenId { get; set; }
        public string Motivo { get; set; } = string.Empty;
        public List<NotaCreditoDetalleCreateDTO> Detalles { get; set; } = new();
    }

    public class NotaCreditoDetalleCreateDTO
    {
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
    }
}