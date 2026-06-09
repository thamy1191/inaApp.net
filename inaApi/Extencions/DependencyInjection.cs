using inaApp.Common.Interface;
using inaApp.Data;
using inaApp.Entities;
using inaApp.Repository;
using inaApp.Services;
using Microsoft.EntityFrameworkCore;

namespace inaApp.Api.Extencions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddAplicationServices(this IServiceCollection services ,
            IConfiguration configuration )
        {
            //base de datos - dbcontext

            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"));
            });


            //inyecciones de dependencia de servicios
            services.AddScoped<IGenericService<Producto>, ProductoService>();
            services.AddScoped<IGenericService<Cliente>, ClienteService>();



            //inyecciones de dependencia de repositorios

            services.AddScoped<IGenericRepository<Producto>, ProductoRepository>();
            services.AddScoped<IGenericRepository<Cliente>, ClienteRepository>();



            return services ;
        }
          
    }
}
