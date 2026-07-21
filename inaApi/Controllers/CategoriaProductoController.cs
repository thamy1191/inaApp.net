using inaApp.Common.Exception;
using inaApp.Common.Interface;
using inaApp.Common.Response;
using inaApp.DTOs.CategoriaProducto;
using Microsoft.AspNetCore.Mvc;

namespace inaApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriaProductoController : ControllerBase
    {
        private readonly IGenericService<CategoriaProductoResponseDTO, CategoriaProductoCreateDTO, CategoriaProductoUpdateDTO> _service;

        public CategoriaProductoController(


            
            IGenericService<CategoriaProductoResponseDTO, CategoriaProductoCreateDTO, CategoriaProductoUpdateDTO> service)
        {


            _service = service;
        }

        // GET: api/CategoriaProducto
        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            try
            {
                var response = await _service.ObtenerTodosAsync();


                return Ok(response);


            }
            catch (NotFoundException ex)
            {
                
                return NotFound(new Response<bool> { Success = false, Message = ex.Message });
            }

            catch (Exception ex)
            {
                return StatusCode(500, new Response<bool> { Success = false, Message = ex.Message });
            }
        }

        // GET: api/CategoriaProducto/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            try
            {
                var response = await _service.ObtenerPorIdAsync(id);
                return Ok(response);

            }

            catch (NotFoundException ex)
            {


                return NotFound(new Response<bool> { Success = false, Message = ex.Message });
            }


            catch (Exception ex)

            {

                return StatusCode(500, new Response<bool> { Success = false, Message = ex.Message });

            }
        }

        // POST: api/CategoriaProducto
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] CategoriaProductoCreateDTO dto)
        {
            try
            {
                var response = await _service.CrearAsync(dto);
                return Ok(response);

            }

            catch (DuplicateNameException ex)
            {


                return Conflict(new Response<bool> { Success = false, Message = ex.Message });
            }


            catch (Exception ex)
            {

                return StatusCode(500, new Response<bool> { Success = false, Message = ex.Message });
            }


        }

        // PUT: api/CategoriaProducto/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] CategoriaProductoUpdateDTO dto)
        {
            try
            {
                if (id != dto.Id)
                    return BadRequest(new Response<bool> { Success = false, Message = "El ID del cuerpo no coincide con el ID de la URL." });

                var response = await _service.ActualizarAsync(dto);
                return Ok(response);


            }
            catch (NotFoundException ex)
            {


                return NotFound(new Response<bool> { Success = false, Message = ex.Message });
            }


            catch (DuplicateNameException ex)


            {
            
                
                return Conflict(new Response<bool> { Success = false, Message = ex.Message });
            }


            catch (Exception ex)
            {


                
                return StatusCode(500, new Response<bool> { Success = false, Message = ex.Message });
            }
        }

        // DELETE: api/CategoriaProducto/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            try
            {
                var response = await _service.EliminarAsync(id);
                return Ok(response);


            }

            catch (NotFoundException ex)
            {


                return NotFound(new Response<bool> { Success = false, Message = ex.Message });
            }


            catch (Exception ex)


            
            {
            
                
                return StatusCode(500, new Response<bool> { Success = false, Message = ex.Message });
            }
        }
    }
}