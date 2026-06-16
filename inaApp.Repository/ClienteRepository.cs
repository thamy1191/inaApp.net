using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using inaApp.Common.Interface;
using inaApp.Data;
using inaApp.Entities;
using Microsoft.EntityFrameworkCore;

namespace inaApp.Repository
{
    public class ClienteRepository : IGenericRepository<Cliente>
    {
        private readonly ApplicationDbContext _context;

        public ClienteRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Cliente>> ObtenerTodosAsync()
        {
            try
            {
                return await _context.Cliente
                    .AsNoTracking()
                    .Where(x => x.Estado == true)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<Cliente> ObtenerPorIdAsync(int id)
        {
            try
            {
                return await _context.Cliente.AsNoTracking().Where(x => x.Id == id && x.Estado == true)
                    .SingleOrDefaultAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<Cliente> CrearAsync(Cliente entity)
        {
            try
            {
                _context.Cliente.Add(entity);
                await _context.SaveChangesAsync();
                return entity;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<Cliente> ActualizarAsync(Cliente entity)
        {
            try
            {
                _context.Cliente.Update(entity);
                await _context.SaveChangesAsync();
                return entity;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<bool> EliminarAsync(int id)
        {
            try
            {
                var cliente = await ObtenerPorIdAsync(id);
                if (cliente == null)
                {
                    return false;
                }
                cliente.Estado = false;
                _context.Cliente.Update(cliente);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}