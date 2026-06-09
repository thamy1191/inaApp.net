using System.Threading.Tasks;
using inaApp.Common.Interface;
using inaApp.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace inaApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class ProductoController : Controller
         
       
    {
        private readonly IGenericService <Producto> _productoService;

        //inyectar el servicio en el controlador 

        public ProductoController(IGenericService<Producto> productoServ)
        {
            _productoService = productoServ;

        }

        [HttpGet]
        // GET: ProductoController
        public async Task<ActionResult> IndexAsync()
        {
            try
            {

                var lista = await _productoService.ObtenerTodosAsync();



                if (lista.Count == 0)
                {

                    return NotFound("nohay datos ");

                }

                return Ok(lista);

            }
            catch (Exception ex)
            {

                return StatusCode(500, " error servidor ");

            }
          
        }

        // GET: api/producto/getById/5
        [HttpGet("getById/{id}")]
        public async Task<ActionResult> GetByIdAsync(int id)
        {
            try

            {
                if (id <= 0)

                    return BadRequest("Id incorrecto");

               
                var producto = await _productoService.ObtenerPorIdAsync(id);

                if (producto == null)

                    return NotFound("No se encontró el producto");

                
                return Ok(producto);
            }

            catch (Exception ex)


            {
                return StatusCode(500, "error servidor");
            }
        }


        // GET: ProductoController/Create
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] Producto producto)
        {
            try
            {
                var result = await _productoService.CrearAsync(producto);

                return Created ("producto creado ",result);
            }
            catch (Exception ex)
            {

                return StatusCode(500, " error servidor ");
            }


        }

   



        // PUT: api/producto/5
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateAsync(int id, [FromBody] Producto producto)
        {
            try
            {
                if (id <= 0)

               return BadRequest("Id incorrecto");

                var productoExiste = await _productoService.ObtenerPorIdAsync(id);

                if (productoExiste == null)

                    return NotFound("No se encontro el producto");

                producto.Id = id;
                var result = await _productoService.ActualizarAsync(producto);
                return Ok(result);
            }


            catch (Exception ex)


            {
                return StatusCode(500, ex.Message);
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

                return result ? Ok("producto eliminado") : BadRequest("Error al eliminar el producto ");


            }
            catch (Exception ex)
            {

                return StatusCode(500, " error servidor ");
            }
        }
    }
}
