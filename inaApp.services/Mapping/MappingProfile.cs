
using AutoMapper;
using inaApp.DTOs.CategoriaProducto;
using inaApp.DTOs.Cliente;
using inaApp.DTOs.Producto;
using inaApp.Entities;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // DTO CREATE ------ ENTIDAD
        CreateMap<ProductoCreateDTO, Producto>();
        CreateMap<ClienteCreateDTO, Cliente>();
        CreateMap<CategoriaProductoCreateDTO, CategoriaProducto>();

        // DTO UPDATE ------ ENTIDAD
        CreateMap<ProductoUpdateDTO, Producto>()
            .ForMember(dest => dest.Estado, opt => opt.Ignore());
        CreateMap<ClienteUpdateDTO, Cliente>();
        CreateMap<CategoriaProductoUpdateDTO, CategoriaProducto>();

        // ENTIDAD ------ DTO RESPONSE
        CreateMap<Producto, ProductoResponseDTO>()
            .ForMember(dest => dest.CategoriaProductoNombre,
                opt => opt.MapFrom(src => src.CategoriaProducto != null ? src.CategoriaProducto.Nombre : null));
        CreateMap<Cliente, ClienteResponseDTO>();
        CreateMap<CategoriaProducto, CategoriaProductoResponseDTO>();
    }
}