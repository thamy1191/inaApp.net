using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using inaApp.Common.Interface;
using inaApp.Entities;

namespace inaApp.Repository
{
    public class ClienteRepository : IGenericRepository<Cliente>
    {
        public  Task<Cliente> ActualizarAsync(Cliente cliente)
        {
            throw new NotImplementedException();
        }
        public Task<Cliente> CrearAsync(Cliente cliente)
        {
            throw new NotImplementedException();
        }
        public  Task<bool> EliminarAsync(int id)
        {
            throw new NotImplementedException();
        }
        public Task<Cliente> ObtenerPorIdAsync(int id)
        {
            throw new NotImplementedException();
        }
        public Task<List<Cliente>> ObtenerTodosAsync()
        {
            var clientes = new List<Cliente>();
            return Task.FromResult(clientes);
        }
    }
}
