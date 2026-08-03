using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using inaApp.Common.Exception;
using inaApp.Common.Interface;
using inaApp.Common.Response;
using inaApp.DTOs.Cliente;
using inaApp.Entities;

namespace inaApp.Services
{
    public class ClienteService : IGenericService<ClienteResponseDTO, ClienteCreateDTO, ClienteUpdateDTO>
    {
        private readonly IGenericRepository<Cliente> _clienteRepo;
        private readonly IMapper _mapper;

        public ClienteService(IGenericRepository<Cliente> clienteRepo, IMapper mapper)
        {
            _clienteRepo = clienteRepo;
            _mapper = mapper;
        }

        public async Task<Response<List<ClienteResponseDTO>>> ObtenerTodosAsync()
        {
            var lista = await _clienteRepo.ObtenerTodosAsync();
            var listaDTOs = _mapper.Map<List<ClienteResponseDTO>>(lista);
            return new Response<List<ClienteResponseDTO>>
            {
                Data = listaDTOs,
                Message = "Clientes obtenidos exitosamente",
                Success = true,
            };
        }

        public async Task<Response<ClienteResponseDTO>> ObtenerPorIdAsync(int id)
        {
            var cliente = await _clienteRepo.ObtenerPorIdAsync(id);
            if (cliente is null)
                throw new NotFoundException($"El cliente con id {id} no existe");
            var clienteResponse = _mapper.Map<ClienteResponseDTO>(cliente);
            return new Response<ClienteResponseDTO>
            {
                Data = clienteResponse,
                Message = "Cliente obtenido exitosamente",
                Success = true,
            };
        }

        public async Task<Response<ClienteResponseDTO>> CrearAsync(ClienteCreateDTO entity)
        {
            // número de identificación duplicado
            var clientes = await _clienteRepo.ObtenerTodosAsync();
            if (clientes.Any(c => c.NumeroIdentificacion.ToLower() == entity.NumeroIdentificacion.ToLower()))
                throw new DuplicateNameException($"El número de identificación {entity.NumeroIdentificacion} ya existe");

            Cliente cliente = _mapper.Map<Cliente>(entity);
            cliente.Estado = true;
            cliente = await _clienteRepo.CrearAsync(cliente);
            var clienteResponse = _mapper.Map<ClienteResponseDTO>(cliente);
            return new Response<ClienteResponseDTO>
            {
                Data = clienteResponse,
                Message = "Cliente creado exitosamente",
                Success = true,
            };
        }

        public async Task<Response<ClienteResponseDTO>> ActualizarAsync(ClienteUpdateDTO entity)
        {
            // número de identificación duplicado
            var clientes = await _clienteRepo.ObtenerTodosAsync();
            if (clientes.Any(c => c.NumeroIdentificacion.ToLower() == entity.NumeroIdentificacion.ToLower() && c.Id != entity.Id))
                throw new DuplicateNameException($"El número de identificación {entity.NumeroIdentificacion} ya existe");

            // Traemos la entidad existente de la base para no perder campos
            // que no vienen en el DTO de actualización (como Estado)
            var clienteExistente = await _clienteRepo.ObtenerPorIdAsync(entity.Id);
            if (clienteExistente is null)
                throw new NotFoundException($"El cliente con id {entity.Id} no existe");

            // Mapea los valores de entity ENCIMA de clienteExistente,
            // conservando Estado y cualquier otro campo no incluido en el DTO
            _mapper.Map(entity, clienteExistente);

            clienteExistente = await _clienteRepo.ActualizarAsync(clienteExistente);
            var clienteResponse = _mapper.Map<ClienteResponseDTO>(clienteExistente);
            return new Response<ClienteResponseDTO>
            {
                Data = clienteResponse,
                Message = "Cliente actualizado exitosamente",
                Success = true,
            };
        }

        public async Task<Response<bool>> EliminarAsync(int id)
        {
            var eliminado = await _clienteRepo.EliminarAsync(id);
            return new Response<bool>
            {
                Data = eliminado,
                Message = "Cliente eliminado exitosamente",
                Success = eliminado,
            };
        }
    }
}