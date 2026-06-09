using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using inaApp.Common.Interface;
using inaApp.Data;
using inaApp.Entities;
using Microsoft.EntityFrameworkCore;

namespace inaApp.Repository
{
    public class ProductoRepository : IGenericRepository<Producto>

    {
        private readonly ApplicationDbContext _context;

        public ProductoRepository(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<Producto> ActualizarAsync(Producto entity)
        {
            try
            {
                var producto = _context.Producto.Local
                            .FirstOrDefault(x => x.Id == entity.Id);

                if (producto != null)
                   _context.Entry(producto).State = EntityState.Detached;

                    _context.Entry(entity).State = EntityState.Modified;
                 await _context.SaveChangesAsync();

                    return entity;

              
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<Producto> CrearAsync(Producto entity)
        {
            try
            {
                      _context.Producto.Add(entity);
                await _context.SaveChangesAsync();
                return entity;


            }
            catch (Exception ex)
            {

                throw ex ;
            }
            
        }

        public async Task<bool> EliminarAsync(int id)
        {
            try
            {
                var producto= await ObtenerPorIdAsync(id);
                if (producto == null) 
                {
                    return false;   
                }
                producto.Estado = false;
                _context.Producto.Update(producto);
                await _context.SaveChangesAsync();
                return  true;

            }
            catch (Exception ex)
            {

                throw ex ;
            }
        }

        public async Task<Producto> ObtenerPorIdAsync(int id)
        {
            try
            {
                var entity = await _context.Producto
                    .Where(x => x.Id == id && x.Estado == true)
                    .SingleOrDefaultAsync();

                return entity; 
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<List<Producto>> ObtenerTodosAsync()
        {
            try
            {
                return await _context.Producto.Where(x=> x.Estado==true).ToListAsync();

            }
            catch (Exception ex)
            {

                throw ex;
            }
          
        }
    }

}
