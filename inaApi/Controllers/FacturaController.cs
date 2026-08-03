using inaApp.Common.Exception;
using inaApp.DTOs.Facturas;
using inaApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace inaApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FacturaController : Controller
    {
        private readonly IFacturaService _facturaService;

        public FacturaController(IFacturaService facturaService)
        {
            _facturaService = facturaService;
        }

        // GET: api/factura
        [HttpGet]
        public async Task<ActionResult> IndexAsync()
        {
            try
            {
                var res = await _facturaService.ObtenerTodosAsync();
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

        // GET: api/factura/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult> GetByIdAsync(int id)
        {
            try
            {
                var factura = await _facturaService.ObtenerPorIdAsync(id);
                return Ok(factura);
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

        // POST: api/factura
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] FacturaCreateDTO facturaDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var result = await _facturaService.CrearAsync(facturaDTO);
                return Created("factura creada", result);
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
                return StatusCode(500, "error servidor");
            }
        }

        // PUT: api/factura/{id}/anular
        [HttpPut("{id}/anular")]
        public async Task<ActionResult> AnularAsync(int id)
        {
            try
            {
                if (id <= 0)
                    return BadRequest("Id inválido.");

                var result = await _facturaService.AnularAsync(id);
                return result.Data ? Ok("factura anulada") : BadRequest("Error al anular la factura");
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "error servidor");
            }
        }
    }
}