using inaApp.Common.Interface;
using inaApp.Data;
using inaApp.DTOs.CategoriaProducto;
using inaApp.DTOs.Cliente;
using inaApp.DTOs.Producto;
using inaApp.Entities;
using inaApp.Repository;
using inaApp.Services;
using InaApp.ProyectoINAApp.Mapping;
using Microsoft.EntityFrameworkCore;
using inaApp.DTOs.Facturas;



namespace InaApp.ProyectoINAApp.Extencions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddAplicationServices
            (this IServiceCollection services,
            IConfiguration configuration)
        {
            // base de datos - dbcontext
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"));
            });

            // profile automapper
            services.AddAutoMapper(fg => { } , typeof(MappingProfile) , typeof(WebMappingProfile));

            // inyecciones de dependencia de servicios
            services.AddScoped<IGenericService<ProductoResponseDTO, ProductoCreateDTO, ProductoUpdateDTO>, ProductoService>();
            services.AddScoped<IGenericService<ClienteResponseDTO, ClienteCreateDTO, ClienteUpdateDTO>, ClienteService>();
            services.AddScoped<IGenericService<CategoriaProductoResponseDTO, CategoriaProductoCreateDTO, CategoriaProductoUpdateDTO>, CategoriaProductoService>();
            services.AddScoped<IFacturaService, FacturaService>();

            // inyecciones de dependencia de repositorios
            services.AddScoped<IGenericRepository<Producto>, ProductoRepository>();
            services.AddScoped<IGenericRepository<Cliente>, ClienteRepository>();
            services.AddScoped<IGenericRepository<CategoriaProducto>, CategoriaProductoRepository>();
            services.AddScoped<CategoriaProductoRepository>();
            services.AddScoped<IFacturaRepository, FacturaRepository>();



            return services;
        }
    }
}
