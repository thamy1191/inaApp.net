using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using inaApp.Entities;

namespace inaApp.Common.Interface
{
    public interface IProductoService
    {
        Task< List< Producto >> ObtenerTodosAsync();
        Task < Producto > ObtenerPorIdAsync(int id);
        Task <Producto> CrearAsync(Producto producto);
        Task <Producto> ActualizarAsync (Producto producto);
        Task <bool> EliminarAsync (int id );






    }
}
