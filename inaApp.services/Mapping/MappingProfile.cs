
using AutoMapper;
using inaApp.DTOs.CategoriaProducto;
using inaApp.DTOs.Cliente;
using inaApp.DTOs.Producto;
using inaApp.Entities;
using inaApp.DTOs.Facturas;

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

        CreateMap<Factura, FacturaResponseDTO>()
            .ForMember(dest => dest.ClienteNombre,
      opt => opt.MapFrom(src =>
          $"{src.Cliente.Nombre} {src.Cliente.PrimerApellido1} {src.Cliente.SegundoApellido}".Trim()))
              .ForMember(dest => dest.NumeroFacturaOrigen,
      opt => opt.MapFrom(src => src.FacturaOrigen != null ? src.FacturaOrigen.NumeroFactura : null));

        CreateMap<Factura, FacturaListDTO>()
            .ForMember(dest => dest.ClienteNombre,
                opt => opt.MapFrom(src =>
                    $"{src.Cliente.Nombre} {src.Cliente.PrimerApellido1} {src.Cliente.SegundoApellido}".Trim()));

        CreateMap<FacturaDetalle, FacturaDetalleResponseDTO>()
            .ForMember(dest => dest.ProductoNombre, opt => opt.MapFrom(src => src.Producto.Nombre));

       
    }
}