using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using inaApp.Common.Exception;
using inaApp.Common.Interface;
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

        public async Task<List<ClienteResponseDTO>> ObtenerTodosAsync()
        {
            var lista = await _clienteRepo.ObtenerTodosAsync();
            var listaDTOs = _mapper.Map<List<ClienteResponseDTO>>(lista);
            return listaDTOs;
        }

        public async Task<ClienteResponseDTO> ObtenerPorIdAsync(int id)
        {
            var cliente = await _clienteRepo.ObtenerPorIdAsync(id);
            if (cliente is null)
                throw new NotFoundException($"El cliente con id {id} no existe");
            var clienteResponse = _mapper.Map<ClienteResponseDTO>(cliente);
            return clienteResponse;
        }

        public async Task<ClienteResponseDTO> CrearAsync(ClienteCreateDTO entity)
        {
            // número de identificación duplicado
            var clientes = await _clienteRepo.ObtenerTodosAsync();
            if (clientes.Any(c => c.NumeroIdentificacion.ToLower() == entity.NumeroIdentificacion.ToLower()))
                throw new DuplicateNameException($"El número de identificación {entity.NumeroIdentificacion} ya existe");

            Cliente cliente = _mapper.Map<Cliente>(entity);
            cliente.Estado = true;
            cliente = await _clienteRepo.CrearAsync(cliente);
            var clienteResponse = _mapper.Map<ClienteResponseDTO>(cliente);
            return clienteResponse;
        }

        public async Task<ClienteResponseDTO> ActualizarAsync(ClienteUpdateDTO entity)
        {
            // número de identificación duplicado
            var clientes = await _clienteRepo.ObtenerTodosAsync();
            if (clientes.Any(c => c.NumeroIdentificacion.ToLower() == entity.NumeroIdentificacion.ToLower() && c.Id != entity.Id))
                throw new DuplicateNameException($"El número de identificación {entity.NumeroIdentificacion} ya existe");

            Cliente cliente = _mapper.Map<Cliente>(entity);
            cliente = await _clienteRepo.ActualizarAsync(cliente);
            var clienteResponse = _mapper.Map<ClienteResponseDTO>(cliente);
            return clienteResponse;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            return await _clienteRepo.EliminarAsync(id);
        }
    }
}