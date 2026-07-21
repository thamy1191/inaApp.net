using System.Threading.Tasks;
using AutoMapper;
using inaApp.Common.Exception;
using inaApp.Common.Interface;
using inaApp.DTOs.CategoriaProducto;
using inaApp.DTOs.Producto;
using inaApp.Entities;
using inaApp.Services;
using InaApp.ProyectoINAApp.Models.Producto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.TagHelpers;

namespace InaApp.ProyectoINAApp.Controllers
{
    public class ProductoController : Controller
    {
        private readonly IGenericService<ProductoResponseDTO, ProductoCreateDTO, ProductoUpdateDTO> _productoService;
        private readonly IGenericService<CategoriaProductoResponseDTO, CategoriaProductoCreateDTO, CategoriaProductoUpdateDTO> _categoriaService;
        private readonly IMapper _mapper;

        public ProductoController(
            IGenericService<ProductoResponseDTO, ProductoCreateDTO, ProductoUpdateDTO> productoServ,
            IGenericService<CategoriaProductoResponseDTO, CategoriaProductoCreateDTO, CategoriaProductoUpdateDTO> categoriaServ,
            IMapper mapper)
        {
            _productoService = productoServ;
            _categoriaService = categoriaServ;
            _mapper = mapper;
        }

        // GET: ProductoController
        public async Task<ActionResult> Index()
        {
            try
            {
                var lista = await _productoService.ObtenerTodosAsync();
                var listaViewModel = _mapper.Map<List<ProductoIndexViewModel>>(lista.Data);
                return View(listaViewModel);
            }
            catch (NotFoundException)
            {
                ViewBag.Message = " no hay producto disponibles.";
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Message = " error de cargar la pagina .";
                return View();
            }
        }

       
      
   
          // GET: ProductoController/Details/5
        public async Task<ActionResult> Details(int id)
        {
            var response = await _productoService.ObtenerPorIdAsync(id);

            if (!response.Success)
            {
                TempData["error"] = response.Message;
                return RedirectToAction(nameof(Index));
            }

            var productoVM = _mapper.Map<ProductoIndexViewModel>(response.Data);
            return View(productoVM);
        
        }
        // GET: ProductoController/Create
        [HttpGet]
        public async Task<ActionResult> Create()
        {
            var categorias = await _categoriaService.ObtenerTodosAsync();
            ViewBag.Categorias = new SelectList(categorias.Data, "Id", "Nombre");
            return View();
        }

        // POST: ProductoController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateAsync(ProductoCreateViewModel productoVM)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var categorias = await _categoriaService.ObtenerTodosAsync();
                    ViewBag.Categorias = new SelectList(categorias.Data, "Id", "Nombre");
                    return View(productoVM);
                }

                var productoDTO = _mapper.Map<ProductoCreateDTO>(productoVM);
                var response = await _productoService.CrearAsync(productoDTO);

                if (!response.Success)
                {
                    ModelState.AddModelError("", response.Message);
                    var categorias = await _categoriaService.ObtenerTodosAsync();
                    ViewBag.Categorias = new SelectList(categorias.Data, "Id", "Nombre");
                    return View(productoVM);
                }

                TempData["Mensaje"] = "producto creado";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                var categorias = await _categoriaService.ObtenerTodosAsync();
                ViewBag.Categorias = new SelectList(categorias.Data, "Id", "Nombre");
                return View(productoVM);
            }
        }

        // GET: ProductoController/Edit/5
        public async Task<ActionResult> EditAsync(int id)
        {
            var response = await _productoService.ObtenerPorIdAsync(id);

            if (!response.Success)
            {
                TempData["error"] = response.Message;
                return RedirectToAction(nameof(Index));
            }

            var categorias = await _categoriaService.ObtenerTodosAsync();
            ViewBag.Categorias = new SelectList(categorias.Data, "Id", "Nombre");

            var productoVM = _mapper.Map<ProductoEditViewModel>(response.Data);
            return View(productoVM);
        }

        // POST: ProductoController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditAsync(ProductoEditViewModel productoEditVM)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var categorias = await _categoriaService.ObtenerTodosAsync();
                    ViewBag.Categorias = new SelectList(categorias.Data, "Id", "Nombre");
                    return View(productoEditVM);
                }

                var productoDTO = _mapper.Map<ProductoUpdateDTO>(productoEditVM);
                var response = await _productoService.ActualizarAsync(productoDTO);

                if (!response.Success)
                {
                    ModelState.AddModelError("", response.Message);
                    var categorias = await _categoriaService.ObtenerTodosAsync();
                    ViewBag.Categorias = new SelectList(categorias.Data, "Id", "Nombre");
                    return View(productoEditVM);
                }

                TempData["Mensaje"] = "producto Modificado";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                var categorias = await _categoriaService.ObtenerTodosAsync();
                ViewBag.Categorias = new SelectList(categorias.Data, "Id", "Nombre");
                return View(productoEditVM);
            }
        }

        // GET: ProductoController/Delete/5
        public async Task<ActionResult> DeleteAsync(int id)
        {
            var response = await _productoService.ObtenerPorIdAsync(id);

            if (!response.Success)
            {
                TempData["error"] = response.Message;
                return RedirectToAction(nameof(Index));
            }

            var productoVM = _mapper.Map<ProductoIndexViewModel>(response.Data);
            return View(productoVM);
        }

        // POST: ProductoController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var response = await _productoService.EliminarAsync(id);
                if (!response.Success)
                {
                    TempData["error"] = response.Message;
                    return RedirectToAction(nameof(Index));
                }

                TempData["Mensaje"] = "producto Eliminado";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}