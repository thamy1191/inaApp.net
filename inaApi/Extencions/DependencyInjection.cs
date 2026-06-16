using inaApp.Common.Interface;
using inaApp.Data;
using inaApp.DTOs.Cliente;
using inaApp.DTOs.Producto;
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
            // profile automapper

            services.AddAutoMapper(cfg => { }, typeof(MappingProfile));

            //inyecciones de dependencia de servicios
            services.AddScoped<IGenericService<ProductoResponseDTO,ProductoCreateDTO,ProductoUpdateDTO>, ProductoService>();
            services.AddScoped<IGenericService<ClienteResponseDTO, ClienteCreateDTO, ClienteUpdateDTO>, ClienteService>();


            //inyecciones de dependencia de repositorios

            services.AddScoped<IGenericRepository<Producto>, ProductoRepository>();
            services.AddScoped<IGenericRepository<Cliente>, ClienteRepository>();



            return services ;
        }
          
    }
}
