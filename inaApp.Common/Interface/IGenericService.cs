using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace inaApp.Common.Interface
{
   public interface IGenericService <TRespose , TCreate , TUpdate>
    {

      
        Task<List<TRespose>> ObtenerTodosAsync();
        Task<TRespose> ObtenerPorIdAsync(int id);
        Task<TRespose> CrearAsync(TCreate entity);
        Task<TRespose> ActualizarAsync(TUpdate entity);
        Task<bool> EliminarAsync(int id);


    }
}
