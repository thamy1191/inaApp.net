using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using inaApp.Common.Interface;

namespace inaApp.Services
{
    public class ProductoService : IProductoService
    {
        private readonly IProductoRepository _productoRepo;

        public ProductoService(IProductoRepository productoRepo)
        {
            _productoRepo = productoRepo;
        }

        public Task<Entities.Producto> ActualizarAsync(Entities.Producto producto)
        {
            throw new NotImplementedException();
        }

        public Task<Entities.Producto> CrearAsync(Entities.Producto producto)
        {
            throw new NotImplementedException();
        }

        public Task<bool> EliminarAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<Entities.Producto> ObtenerPorIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Entities.Producto>> ObtenerTodosAsync()
        {
            return await _productoRepo.ObtenerTodosAsync();

        }
    }
}
