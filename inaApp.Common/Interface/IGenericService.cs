using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using inaApp.Entities;

namespace inaApp.Common.Interface
{
   public interface IGenericService <E>
    {
        Task<List<E>> ObtenerTodosAsync();
        Task<E> ObtenerPorIdAsync(int id);
        Task<E> CrearAsync(E entity);
        Task<E> ActualizarAsync(E entity);
        Task<bool> EliminarAsync(int id);


    }
}
