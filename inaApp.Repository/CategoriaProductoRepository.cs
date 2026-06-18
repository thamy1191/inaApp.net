using inaApp.Common.Interface;
using inaApp.Data;
using inaApp.Entities;
using Microsoft.EntityFrameworkCore;

namespace inaApp.Repository
{
    public class CategoriaProductoRepository : IGenericRepository<CategoriaProducto>
    {
        private readonly ApplicationDbContext _context;

        public CategoriaProductoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<CategoriaProducto>> ObtenerTodosAsync()
        {
            try
            {
                return await _context.CategoriaProducto
                    .AsNoTracking()
                    .Where(x => x.Estado == true)
                    .ToListAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<CategoriaProducto> ObtenerPorIdAsync(int id)
        {
            try
            {
                return await _context.CategoriaProducto
                    .AsNoTracking()
                    .Where(x => x.Id == id && x.Estado == true)
                    .SingleOrDefaultAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

       
        public async Task<CategoriaProducto> ObtenerPorIdIgnorandoEstadoAsync(int id)
        {
            try
            {
                return await _context.CategoriaProducto
                    .AsNoTracking()
                    .Where(x => x.Id == id)
                    .SingleOrDefaultAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<CategoriaProducto> CrearAsync(CategoriaProducto entity)
        {
            try
            {
                _context.CategoriaProducto.Add(entity);
                await _context.SaveChangesAsync();
                return entity;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<CategoriaProducto> ActualizarAsync(CategoriaProducto entity)
        {
            try
            {
                _context.CategoriaProducto.Update(entity);
                await _context.SaveChangesAsync();
                return entity;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<bool> EliminarAsync(int id)
        {
            try
            {
                var categoria = await _context.CategoriaProducto
                    .Where(x => x.Id == id && x.Estado == true)
                    .SingleOrDefaultAsync();

                if (categoria == null)
                    return false;

                categoria.Estado = false;
                _context.CategoriaProducto.Update(categoria);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}