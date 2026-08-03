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
    public interface IFacturaRepository : IGenericRepository<Factura>
    {
        Task<bool> ExisteNumeroFacturaAsync(string numeroFactura);
    }
    public class FacturaRepository : IFacturaRepository
    {
        private readonly ApplicationDbContext _context;
        public FacturaRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<Factura>> ObtenerTodosAsync()
        {
            try
            {
                return await _context.Factura
                    .AsNoTracking()
                    .Include(f => f.Cliente)
                    .Include(f => f.FacturaOrigen)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<Factura> ObtenerPorIdAsync(int id)
        {
            try
            {
                return await _context.Factura
                    .AsNoTracking()
                    .Include(f => f.Cliente)
                    .Include(f => f.FacturaOrigen)
                    .Include(f => f.Detalles)
                        .ThenInclude(d => d.Producto)
                    .Where(x => x.Id == id)
                    .SingleOrDefaultAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<Factura> CrearAsync(Factura entity)
        {
            try
            {
                _context.Factura.Add(entity);
                await _context.SaveChangesAsync();
                return entity;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<Factura> ActualizarAsync(Factura entity)
        {
            try
            {
                _context.Factura.Update(entity);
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
                var factura = await _context.Factura.SingleOrDefaultAsync(x => x.Id == id);
                if (factura == null)
                {
                    return false;
                }
                factura.Estado = false;
                _context.Factura.Update(factura);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<bool> ExisteNumeroFacturaAsync(string numeroFactura)
        {
            try
            {
                return await _context.Factura
                    .AsNoTracking()
                    .AnyAsync(x => x.NumeroFactura == numeroFactura);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}