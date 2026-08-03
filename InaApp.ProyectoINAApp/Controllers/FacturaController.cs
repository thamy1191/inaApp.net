using AutoMapper;
using inaApp.Common.Enums;
using inaApp.Common.Exception;
using inaApp.Common.Interface;
using inaApp.DTOs.Cliente;
using inaApp.DTOs.Facturas;
using inaApp.DTOs.Producto;
using inaApp.Services;
using InaApp.ProyectoINAApp.Models.Factura;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InaApp.ProyectoINAApp.Controllers
{
    public class FacturaController : Controller
    {
        private readonly IFacturaService _facturaService;
        private readonly IGenericService<ClienteResponseDTO, ClienteCreateDTO, ClienteUpdateDTO> _clienteService;
        private readonly IGenericService<ProductoResponseDTO, ProductoCreateDTO, ProductoUpdateDTO> _productoService;
        private readonly IMapper _mapper;

        public FacturaController(
            IFacturaService facturaService,
            IGenericService<ClienteResponseDTO, ClienteCreateDTO, ClienteUpdateDTO> clienteService,
            IGenericService<ProductoResponseDTO, ProductoCreateDTO, ProductoUpdateDTO> productoService,
            IMapper mapper)
        {
            _facturaService = facturaService;
            _clienteService = clienteService;
            _productoService = productoService;
            _mapper = mapper;
        }

        // GET: FacturaController
        public async Task<ActionResult> Index()
        {
            try
            {
                var lista = await _facturaService.ObtenerTodosAsync();
                var listaViewModel = _mapper.Map<List<FacturaIndexViewModel>>(lista.Data);
                return View(listaViewModel);
            }
            catch (NotFoundException)
            {
                ViewBag.Message = "no hay facturas disponibles.";
                return View(new List<FacturaIndexViewModel>());
            }

            catch (Exception)
            {
                ViewBag.Message = "error al cargar la página.";
                return View(new List<FacturaIndexViewModel>());
            }
        }

        // GET: FacturaController/Details/5
        public async Task<ActionResult> Details(int id)
        {
            var response = await _facturaService.ObtenerPorIdAsync(id);

            if (!response.Success)
            {
                TempData["error"] = response.Message;
                return RedirectToAction(nameof(Index));
            }

            var facturaVM = _mapper.Map<FacturaDetailsViewModel>(response.Data);
            return View(facturaVM);
        }

        // GET: FacturaController/Create
        [HttpGet]
        public async Task<ActionResult> Create()
        {
            var vm = new FacturaCreateViewModel();
            await CargarListasAsync(vm);
            return View(vm);
        }

        // POST: FacturaController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(FacturaCreateViewModel vm)
        {
            try
            {
                if (vm.Detalles == null || !vm.Detalles.Any())
                {
                    ModelState.AddModelError("", "Debe agregar al menos un producto.");
                    await CargarListasAsync(vm);
                    return View(vm);
                }

                var dto = new FacturaCreateDTO
                {
                    ClienteId = vm.ClienteId,
                    Descuento = vm.Descuento,
                    Detalles = vm.Detalles.Select(d => new FacturaDetalleCreateDTO
                    {
                        ProductoId = d.ProductoId,
                        Cantidad = d.Cantidad,
                        PorcentajeDescuento = d.PorcentajeDescuento
                    }).ToList()
                };

                var response = await _facturaService.CrearAsync(dto);

                if (!response.Success)
                {
                    ModelState.AddModelError("", response.Message);
                    await CargarListasAsync(vm);
                    return View(vm);
                }

                TempData["Mensaje"] = "Factura creada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                await CargarListasAsync(vm);
                return View(vm);
            }
        }

        // GET: FacturaController/Anular/5
        public async Task<ActionResult> Anular(int id)
        {
            var response = await _facturaService.ObtenerPorIdAsync(id);

            if (!response.Success)
            {
                TempData["error"] = response.Message;
                return RedirectToAction(nameof(Index));
            }

            var facturaVM = _mapper.Map<FacturaDetailsViewModel>(response.Data);
            return View(facturaVM);
        }

        // POST: FacturaController/Anular/5
        [HttpPost, ActionName("Anular")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> AnularConfirmed(int id)
        {
            try
            {
                var response = await _facturaService.AnularAsync(id);
                if (!response.Success)
                {
                    TempData["error"] = response.Message;
                    return RedirectToAction(nameof(Index));
                }

                TempData["Mensaje"] = "Factura anulada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                TempData["error"] = "No se pudo anular la factura.";
                return RedirectToAction(nameof(Index));
            }
        }
        // GET: FacturaController/NotaCredito/5
        [HttpGet]
        public async Task<ActionResult> NotaCredito(int id)
        {
            var response = await _facturaService.ObtenerPorIdAsync(id);

            if (!response.Success)
            {
                TempData["error"] = response.Message;
                return RedirectToAction(nameof(Index));
            }

            var factura = response.Data;

            if (factura.TipoDocumento != Enumeradores.TipoDocumento.FacturaElectronica)
            {
                TempData["error"] = "Solo se pueden generar Notas de Crédito a partir de una Factura Electrónica.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var vm = new NotaCreditoCreateViewModel
            {
                FacturaOrigenId = factura.Id,
                NumeroFacturaOrigen = factura.NumeroFactura,
                ClienteNombre = factura.ClienteNombre,
                Lineas = factura.Detalles.Select(d => new NotaCreditoLineaViewModel
                {
                    ProductoId = d.ProductoId,
                    ProductoNombre = d.ProductoNombre,
                    CantidadFacturada = d.Cantidad,
                    CantidadAAcreditar = 0
                }).ToList()
            };

            return View(vm);
        }

        // POST: FacturaController/NotaCredito/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> NotaCredito(NotaCreditoCreateViewModel vm)
        {
            try
            {
                var detallesAAcreditar = vm.Lineas
                    .Where(l => l.CantidadAAcreditar > 0)
                    .Select(l => new NotaCreditoDetalleCreateDTO
                    {
                        ProductoId = l.ProductoId,
                        Cantidad = l.CantidadAAcreditar
                    }).ToList();

                if (!detallesAAcreditar.Any())
                {
                    ModelState.AddModelError("", "Debe indicar la cantidad a acreditar de al menos un producto.");
                    return View(vm);
                }

                var dto = new NotaCreditoCreateDTO
                {
                    FacturaOrigenId = vm.FacturaOrigenId,
                    Motivo = vm.Motivo,
                    Detalles = detallesAAcreditar
                };

                var response = await _facturaService.GenerarNotaCreditoAsync(dto);

                if (!response.Success)
                {
                    ModelState.AddModelError("", response.Message);
                    return View(vm);
                }

                TempData["Mensaje"] = "Nota de Crédito generada correctamente.";
                return RedirectToAction(nameof(Details), new { id = response.Data.Id });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(vm);
            }
        }

        private async Task CargarListasAsync(FacturaCreateViewModel vm)
        {
            var clientes = await _clienteService.ObtenerTodosAsync();
            var productos = await _productoService.ObtenerTodosAsync();

            vm.Clientes = clientes.Data.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = $"{c.Nombre} {c.PrimerApellido1}"
            });

            vm.Productos = productos.Data.Select(p => new SelectListItem
            {
                Value = p.Id.ToString(),
                Text = $"{p.Nombre} (Stock: {p.Stock})"
            });


            ViewBag.ProductosCompletos = productos.Data;
            ViewBag.ClientesCompletos = clientes.Data;
        }

    }
}