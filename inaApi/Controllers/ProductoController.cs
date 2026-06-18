using System.Linq.Expressions;
using System.Threading.Tasks;
using inaApp.Common.Exception;
using inaApp.Common.Interface;
using inaApp.DTOs.Producto;
using inaApp.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace inaApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class ProductoController : Controller


    {
        private readonly IGenericService<ProductoResponseDTO, ProductoCreateDTO, ProductoUpdateDTO> _productoService;

        //inyectar el servicio en el controlador 

        public ProductoController(IGenericService<ProductoResponseDTO, ProductoCreateDTO, ProductoUpdateDTO> productoServ)
        {
            _productoService = productoServ;

        }

        [HttpGet]
        // GET: ProductoController
        public async Task<ActionResult> IndexAsync()
        {
            try
            {
                var res = await _productoService.ObtenerTodosAsync();
                return Ok(res);
            }

            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }

            catch (Exception)
            {
                return StatusCode(500, "Error servidor. Contacte con el administrador");
            }
        }

        // GET: api/producto/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult> GetByIdAsync(int id)
        {
            try

            {
                var producto = await _productoService.ObtenerPorIdAsync(id);

                return Ok(producto);
            }

            catch (NotFoundException ex)
            {

                return NotFound(ex.Message);
            }
            


            catch (Exception ex)
            {

                return StatusCode(500, "Error de servidor");
            }


        }


        // GET: ProductoController/Create
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] ProductoCreateDTO productoDTO)
        {
            try
            {
                // producto.Estado = true;
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);
                var result = await _productoService.CrearAsync(productoDTO);
                return Created("producto creado ", result);
            }
            catch (InvalidPriceException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidStockException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (DuplicateNameException ex)
            {
                return Conflict(ex.Message);
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ArgumentException ex)       
            {
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, " error servidor ");
            }
        }




        // PUT: api/producto/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> EditAsync(int id, [FromBody] ProductoUpdateDTO productoDTO)
        {
            try
            {
                if (id != productoDTO.Id)
                    return BadRequest("El ID del cuerpo no coincide con el ID de la URL.");

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var result = await _productoService.ActualizarAsync(productoDTO);

                return Ok(" producto modificado ");

            }

            catch (InvalidPriceException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (DuplicateNameException ex)
            {

                return Conflict(ex.Message);
            }

            catch (InvalidStockException ex)
            {

                return BadRequest(ex.Message);
            }
            
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message + " | " + ex.InnerException?.Message);
            }

        }



        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAsync(int id)

        {

            try
            {
                if (id <= 0)
                    return BadRequest("Error al eliminar , id Incorrecto");

                var result = await _productoService.EliminarAsync(id);

                return result.Data ? Ok("producto eliminado") : BadRequest("Error al eliminar el producto ");


            }
            catch (Exception ex)
            {

                return StatusCode(500, " error servidor ");
            }
        }
    }
}
