
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace inaApp.DTOs.Facturas
{
    public class FacturaDetalleCreateDTO
    {
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }

        // ---- Campo nuevo: descuento por línea ----
        public decimal PorcentajeDescuento { get; set; } = 0;
    }
}