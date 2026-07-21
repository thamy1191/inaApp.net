using inaApp.Common.Exception;
using inaApp.Common.Interface;
using inaApp.DTOs.Cliente;
using Microsoft.AspNetCore.Mvc;
namespace inaApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClienteController : Controller
    {
        private readonly IGenericService<ClienteResponseDTO, ClienteCreateDTO, ClienteUpdateDTO> _clienteService;
        public ClienteController(IGenericService<ClienteResponseDTO, ClienteCreateDTO, ClienteUpdateDTO> clienteService)
        {
            _clienteService = clienteService;
        }
        // GET: api/cliente
        [HttpGet]
        public async Task<ActionResult> IndexAsync()
        {
            try
            {
                var lista = await _clienteService.ObtenerTodosAsync();
                if (lista.Data.Count == 0)



                    return NotFound("No hay clientes registrados");

                return Ok(lista);
            }


            catch (Exception)


            {
               
              
                return StatusCode(500, "Error de servidor");
            }

        }
        // GET: api/cliente/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult> GetByIdAsync(int id)
        {
            try
            {
                var cliente = await _clienteService.ObtenerPorIdAsync(id);
                return Ok(cliente);
            }


            catch (NotFoundException ex)
            {


                return NotFound(ex.Message);


            }
            catch (Exception)


            {
               
                
                return StatusCode(500, "Error de servidor");
            }
        }
        // POST: api/cliente
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] ClienteCreateDTO clienteDTO)
        {
            try
            {
                if (!ModelState.IsValid)

                    return BadRequest(ModelState);


                var result = await _clienteService.CrearAsync(clienteDTO);

                return Created("cliente creado", result);

            }
            catch (DuplicateNameException ex)


            
            {
             
                
                return Conflict(ex.Message);
            }


            catch (Exception)
            {
              
                
                return StatusCode(500, "Error de servidor");
            }


        }
        // PUT: api/cliente/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> EditAsync(int id, [FromBody] ClienteUpdateDTO clienteDTO)
        {
            try
            {
                if (id != clienteDTO.Id)
                    return BadRequest("El ID del cuerpo no coincide con el ID de la URL.");

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);


                var result = await _clienteService.ActualizarAsync(clienteDTO);
                return Ok("Cliente modificado");


            }
            catch (DuplicateNameException ex)
            {


                return Conflict(ex.Message);
            }


            catch (Exception)
            {


                return StatusCode(500, "Error de servidor");
            }
        }
        // DELETE: api/cliente/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAsync(int id)
        {
            try
            {
                if (id <= 0)
                    return BadRequest("Error al eliminar, id incorrecto");


                var result = await _clienteService.EliminarAsync(id);


                return result.Data ? Ok("Cliente eliminado") : BadRequest("Error al eliminar el cliente");
            }
            catch (Exception)

            {
             
                
                return StatusCode(500, "Error de servidor");
            }
        }
    }
}