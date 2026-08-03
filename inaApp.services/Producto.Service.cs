using AutoMapper;
using inaApp.Common.Exception;
using inaApp.Common.Interface;
using inaApp.Common.Response;
using inaApp.DTOs.Producto;
using inaApp.Entities;
using inaApp.Repository;


namespace inaApp.Services
{
    public class ProductoService : IGenericService<ProductoResponseDTO, ProductoCreateDTO, ProductoUpdateDTO>
    {
        private readonly IGenericRepository<Producto> _productoRepo;
        private readonly CategoriaProductoRepository _categoriaRepo;
        private readonly IMapper _mapper;

        public ProductoService(
            IGenericRepository<Producto> productoRepo,
            CategoriaProductoRepository categoriaRepo,
            IMapper mapper)
        {
            _productoRepo = productoRepo;
            _categoriaRepo = categoriaRepo;
            _mapper = mapper;
        }

        public async Task<Response<List<ProductoResponseDTO>>> ObtenerTodosAsync()
        {
            var lista = await _productoRepo.ObtenerTodosAsync();

            if (!lista.Any())
                throw new NotFoundException("No se encontraron productos.");

            return new Response<List<ProductoResponseDTO>>
            {
                Data = _mapper.Map<List<ProductoResponseDTO>>(lista),
                Message = "Productos obtenidos exitosamente.",
                Success = true
            };
        }

        public async Task<Response<ProductoResponseDTO>> ObtenerPorIdAsync(int id)
        {
            var producto = await _productoRepo.ObtenerPorIdAsync(id);

            if (producto is null)
                throw new NotFoundException($"El producto con id {id} no existe.");

            return new Response<ProductoResponseDTO>
            {
                Data = _mapper.Map<ProductoResponseDTO>(producto),
                Message = "Producto obtenido exitosamente.",
                Success = true
            };
        }

        public async Task<Response<ProductoResponseDTO>> CrearAsync(ProductoCreateDTO entity)
        {
            // Regla 2: Precio mayor que cero
            if (entity.Precio <= 0)
                throw new InvalidPriceException("El precio debe ser mayor a 0.");

            // Regla 3: Stock mayor que cero
            if (entity.Stock <= 0)
                throw new InvalidStockException("El stock debe ser mayor a 0.");

            // Regla 4: Nombre único
            var productos = await _productoRepo.ObtenerTodosAsync();
            if (productos.Any(p => p.Nombre.ToLower() == entity.Nombre.ToLower()))
                throw new DuplicateNameException($"Ya existe un producto con el nombre '{entity.Nombre}'.");

            // Regla 5 y 6: buscar ignorando estado
            var categoria = await _categoriaRepo.ObtenerPorIdIgnorandoEstadoAsync(entity.CategoriaProductoId);

            if (categoria is null)
                throw new NotFoundException($"La categoría con id {entity.CategoriaProductoId} no existe.");

            if (!categoria.Estado)
                throw new ArgumentException($"La categoría con id {entity.CategoriaProductoId} está inactiva.");

            // Regla nueva: porcentaje de impuesto válido (0-100)
            if (entity.PorcentajeImpuesto < 0 || entity.PorcentajeImpuesto > 100)
                throw new ArgumentException("El porcentaje de impuesto debe estar entre 0 y 100.");

            // Regla nueva: descuento máximo permitido válido (0-100)
            if (entity.DescuentoMaximo < 0 || entity.DescuentoMaximo > 100)
                throw new ArgumentException("El descuento máximo permitido debe estar entre 0 y 100.");

            var producto = _mapper.Map<Producto>(entity);
            producto = await _productoRepo.CrearAsync(producto);

            // Recarga con Include para devolver CategoriaProductoNombre
            producto = await _productoRepo.ObtenerPorIdAsync(producto.Id);

            return new Response<ProductoResponseDTO>
            {
                Data = _mapper.Map<ProductoResponseDTO>(producto),
                Message = "Producto creado exitosamente.",
                Success = true
            };
        }

        public async Task<Response<ProductoResponseDTO>> ActualizarAsync(ProductoUpdateDTO entity)
        {
            // Regla 7: Producto debe existir
            var existe = await _productoRepo.ObtenerPorIdAsync(entity.Id);
            if (existe is null)
                throw new NotFoundException($"El producto con id {entity.Id} no existe.");

            // Regla 2: Precio mayor que cero
            if (entity.Precio <= 0)
                throw new InvalidPriceException("El precio debe ser mayor a 0.");

            // Regla 3: Stock mayor que cero
            if (entity.Stock <= 0)
                throw new InvalidStockException("El stock debe ser mayor a 0.");

            // Regla 4: Nombre unico (excluyendo el mismo producto)
            var productos = await _productoRepo.ObtenerTodosAsync();
            if (productos.Any(p => p.Nombre.ToLower() == entity.Nombre.ToLower() && p.Id != entity.Id))
                throw new DuplicateNameException($"Ya existe un producto con el nombre '{entity.Nombre}'.");

            // Regla 8: Categoría debe existir al actualizar
            var categoria = await _categoriaRepo.ObtenerPorIdIgnorandoEstadoAsync(entity.CategoriaProductoId);
            if (categoria is null)
                throw new NotFoundException($"La categoría con id {entity.CategoriaProductoId} no existe.");

            // Regla nueva: porcentaje de impuesto válido (0-100)
            if (entity.PorcentajeImpuesto < 0 || entity.PorcentajeImpuesto > 100)
                throw new ArgumentException("El porcentaje de impuesto debe estar entre 0 y 100.");

            // Regla nueva: descuento máximo permitido válido (0-100)
            if (entity.DescuentoMaximo < 0 || entity.DescuentoMaximo > 100)
                throw new ArgumentException("El descuento máximo permitido debe estar entre 0 y 100.");

            _mapper.Map(entity, existe);
            await _productoRepo.ActualizarAsync(existe);


            return new Response<ProductoResponseDTO>
            {
                Data = _mapper.Map<ProductoResponseDTO>(existe),
                Message = "Producto actualizado exitosamente.",
                Success = true
            };
        }

        public async Task<Response<bool>> EliminarAsync(int id)
        {
            var existe = await _productoRepo.ObtenerPorIdAsync(id);
            if (existe is null)
                throw new NotFoundException($"El producto con id {id} no existe.");

            var eliminado = await _productoRepo.EliminarAsync(id);

            return new Response<bool>
            {
                Data = eliminado,
                Message = "Producto eliminado exitosamente.",
                Success = eliminado
            };
        }
    }
}