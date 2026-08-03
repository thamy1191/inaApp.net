using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inaApp.DTOs.Facturas
{
    public class FacturaCreateDTO
    {
        public int ClienteId { get; set; }
        public decimal Descuento { get; set; } = 0;
        public List<FacturaDetalleCreateDTO> Detalles { get; set; } = new();

    }
}
