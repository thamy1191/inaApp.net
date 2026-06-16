using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using inaApp.Entities;
using inaApp.DTOs.Producto;
using inaApp.DTOs.Cliente;


public class MappingProfile : Profile
{
    public MappingProfile()

    {
        //DTO ----- ENTIDAD


        CreateMap<ProductoCreateDTO, Producto>();

        CreateMap<ClienteCreateDTO, Cliente>();


        //DTO UPDATE   ------ ENTIDAD

        CreateMap<ProductoUpdateDTO, Producto>();

        CreateMap<ClienteUpdateDTO, Cliente>();



        // ENTIDAD ----- DTO  RESPONSE 

        CreateMap<Producto, ProductoResponseDTO>();

        CreateMap<Cliente, ClienteResponseDTO>();
    }
}