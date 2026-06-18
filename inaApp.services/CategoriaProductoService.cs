
using AutoMapper;
using inaApp.Common.Exception;
using inaApp.Common.Interface;
using inaApp.Common.Response;
using inaApp.DTOs.CategoriaProducto;
using inaApp.Entities;
 
namespace inaApp.Services
{
    public class CategoriaProductoService : IGenericService<CategoriaProductoResponseDTO, CategoriaProductoCreateDTO, CategoriaProductoUpdateDTO>
    {
        private readonly IGenericRepository<CategoriaProducto> _categoriaRepo;
        private readonly IMapper _mapper;

        public CategoriaProductoService(IGenericRepository<CategoriaProducto> categoriaRepo, IMapper mapper)
        {
            _categoriaRepo = categoriaRepo;
            _mapper = mapper;
        }

        public async Task<Response<List<CategoriaProductoResponseDTO>>> ObtenerTodosAsync()
        {
            var lista = await _categoriaRepo.ObtenerTodosAsync();

            if (!lista.Any())
                throw new NotFoundException("No se encontraron categorías.");

            return new Response<List<CategoriaProductoResponseDTO>>
            {
                Data = _mapper.Map<List<CategoriaProductoResponseDTO>>(lista),
                Message = "Categorías obtenidas exitosamente.",
                Success = true
            };
        }

        public async Task<Response<CategoriaProductoResponseDTO>> ObtenerPorIdAsync(int id)
        {
            var categoria = await _categoriaRepo.ObtenerPorIdAsync(id);

            if (categoria is null)
                throw new NotFoundException($"La categoría con id {id} no existe.");

            return new Response<CategoriaProductoResponseDTO>
            {
                Data = _mapper.Map<CategoriaProductoResponseDTO>(categoria),
                Message = "Categoría obtenida exitosamente.",
                Success = true
            };
        }

        public async Task<Response<CategoriaProductoResponseDTO>> CrearAsync(CategoriaProductoCreateDTO entity)
        {
            // Regla 1: Nombre obligatorio (ya validado por [Required] en el DTO, pero doble check)
            if (string.IsNullOrWhiteSpace(entity.Nombre))
                throw new ArgumentException("El nombre de la categoría es obligatorio.");

            // Regla 2: Nombre único
            var categorias = await _categoriaRepo.ObtenerTodosAsync();
            if (categorias.Any(c => c.Nombre.ToLower() == entity.Nombre.ToLower()))
                throw new DuplicateNameException($"Ya existe una categoría con el nombre '{entity.Nombre}'.");

            var categoria = _mapper.Map<CategoriaProducto>(entity);
            categoria = await _categoriaRepo.CrearAsync(categoria);

            return new Response<CategoriaProductoResponseDTO>
            {
                Data = _mapper.Map<CategoriaProductoResponseDTO>(categoria),
                Message = "Categoría creada exitosamente.",
                Success = true
            };
        }

        public async Task<Response<CategoriaProductoResponseDTO>> ActualizarAsync(CategoriaProductoUpdateDTO entity)
        {
            // Regla 3: No permitir actualizar categorías inexistentes
            var existe = await _categoriaRepo.ObtenerPorIdAsync(entity.Id);
            if (existe is null)
                throw new NotFoundException($"La categoría con id {entity.Id} no existe.");

            // Regla 2: Nombre único (excluyendo la misma categoría)
            var categorias = await _categoriaRepo.ObtenerTodosAsync();
            if (categorias.Any(c => c.Nombre.ToLower() == entity.Nombre.ToLower() && c.Id != entity.Id))
                throw new DuplicateNameException($"Ya existe una categoría con el nombre '{entity.Nombre}'.");

            var categoria = _mapper.Map<CategoriaProducto>(entity);
            categoria = await _categoriaRepo.ActualizarAsync(categoria);

            return new Response<CategoriaProductoResponseDTO>
            {
                Data = _mapper.Map<CategoriaProductoResponseDTO>(categoria),
                Message = "Categoría actualizada exitosamente.",
                Success = true
            };
        }

        public async Task<Response<bool>> EliminarAsync(int id)
        {
            // Regla 4: No permitir eliminar categorías inexistentes
            var existe = await _categoriaRepo.ObtenerPorIdAsync(id);
            if (existe is null)
                throw new NotFoundException($"La categoría con id {id} no existe.");

            var eliminado = await _categoriaRepo.EliminarAsync(id);

            return new Response<bool>
            {
                Data = eliminado,
                Message = "Categoría eliminada exitosamente.",
                Success = eliminado
            };
        }
    }
}