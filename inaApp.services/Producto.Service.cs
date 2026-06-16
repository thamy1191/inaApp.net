using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using AutoMapper;
using inaApp.Common.Exception;
using inaApp.Common.Interface;
using inaApp.DTOs.Producto;
using inaApp.Entities;

namespace inaApp.Services
{
    public class ProductoService : IGenericService < ProductoResponseDTO,ProductoCreateDTO ,ProductoUpdateDTO >
    {
        private readonly IGenericRepository<Producto> _productoRepo;
        private readonly IMapper _mapper;

        public ProductoService(IGenericRepository<Producto> productoRepo, IMapper mapper)
        {
            _productoRepo = productoRepo;
            _mapper = mapper ;


        }




        public async Task<ProductoResponseDTO> ActualizarAsync(ProductoUpdateDTO entity)
        {
            // regla de negocio
            // precio de mayor a menor - InvalidPriceException

            if (entity.Precio <= 0)
            {
                throw new InvalidPriceException("elprecio debe ser mayor a 0");

            }


            
            // stock nagativo o 0 --invalidStockException

            if (entity.Stock <= 0)
            {
                throw new InvalidStockException(" El stock debe ser mayor a 0 ");


            }
            var producto = _mapper.Map<Producto>(entity);
            producto = await _productoRepo.ActualizarAsync(producto);

            var productoRespone = _mapper.Map<ProductoResponseDTO>(producto);

            return new ProductoResponseDTO();
        }

        public async Task<ProductoResponseDTO> CrearAsync(ProductoCreateDTO entity)
        {

            //regla de negocio 
            // precio de mayor a menor - InvalidPriceException

            if (entity.Precio <= 0)
            {
                throw new InvalidPriceException ("elprecio debe ser mayor a 0");

            }

          
            //nombre repetido -- DuplicateProductNameException
            var productos = await _productoRepo.ObtenerTodosAsync();
            if (productos.Any(p => p.Nombre.ToLower() == entity.Nombre.ToLower()))

            {

                throw new DuplicateNameException($"El nombre {entity.Nombre} ya existe");

            }
            // stock nagativo o 0 --invalidStockException

            if (entity.Stock <= 0)
            {
                throw new InvalidStockException(" El stock debe ser mayor a 0 ");


             }

            //convertir el DTO a entity y guardarlo en la bas de dato
            // Producto producto = new Producto
            //  {

            //    Nombre = entity.Nombre,
            //    Precio = entity.Precio,
            //     Stock = entity.Stock,
            //    Descripcion = entity.Descripcion,
            //       Estado = true
            // };

           Producto producto = _mapper.Map<Producto>(entity);


            producto = await _productoRepo.CrearAsync(producto);


            ProductoResponseDTO productoResponse= _mapper.Map<ProductoResponseDTO>(producto);
            return productoResponse;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            return await _productoRepo.EliminarAsync(id);
        }

        public async Task<ProductoResponseDTO> ObtenerPorIdAsync(int id)
        {
            var pro = await _productoRepo.ObtenerPorIdAsync(id);


            if (pro is null)

            {
                throw new NotFoundException ($" el producto con id {id} no existe");


            }

            var productoReponse = _mapper.Map < ProductoResponseDTO > (pro);
;
            return new ProductoResponseDTO();
        }

        public async Task<List<ProductoResponseDTO>> ObtenerTodosAsync()
        {
            var lista = await _productoRepo.ObtenerTodosAsync();
            var listaDTOs = _mapper.Map<List<ProductoResponseDTO>>(lista);

            return listaDTOs;
        }
    }

}
