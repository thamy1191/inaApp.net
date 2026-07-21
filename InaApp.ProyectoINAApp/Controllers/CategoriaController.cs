using System.Threading.Tasks;
using AutoMapper;
using inaApp.Common.Exception;
using inaApp.Common.Interface;
using inaApp.DTOs.CategoriaProducto;
using InaApp.ProyectoINAApp.Models.Categoria;
using Microsoft.AspNetCore.Mvc;

namespace InaApp.ProyectoINAApp.Controllers
{
    public class CategoriaController : Controller
    {
        private readonly IGenericService<CategoriaProductoResponseDTO, CategoriaProductoCreateDTO, CategoriaProductoUpdateDTO> _categoriaService;
        private readonly IMapper _mapper;

        public CategoriaController(
            IGenericService<CategoriaProductoResponseDTO, CategoriaProductoCreateDTO, CategoriaProductoUpdateDTO> categoriaService,
            IMapper mapper)
        {
            _categoriaService = categoriaService;
            _mapper = mapper;
        }

        // GET: Categoria
        public async Task<ActionResult> Index()
        {
            try
            {
                var lista = await _categoriaService.ObtenerTodosAsync();
                var listaViewModel = _mapper.Map<List<CategoriaIndexViewModel>>(lista.Data);
                return View(listaViewModel);
            }
            catch (NotFoundException)
            {
                ViewBag.Message = "No hay categorías disponibles.";
                return View(new List<CategoriaIndexViewModel>());
            }
        }

        // GET: Categoria/Details/5
        // GET: ProductoController/Details/5
        // GET: Categoria/Details/5
        public async Task<ActionResult> Details(int id)
        {
            try
            {
                var response = await _categoriaService.ObtenerPorIdAsync(id);
                var viewModel = _mapper.Map<CategoriaIndexViewModel>(response.Data); // 👈 cambio aquí
                return View(viewModel);
            }
            catch (NotFoundException)
            {
                TempData["Error"] = "La categoría no existe.";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Categoria/Create
        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        // POST: Categoria/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(CategoriaCreateViewModel categoriaVM)
        {
            if (!ModelState.IsValid)
            {
                return View(categoriaVM);
            }

            try
            {
                var categoriaDTO = _mapper.Map<CategoriaProductoCreateDTO>(categoriaVM);
                await _categoriaService.CrearAsync(categoriaDTO);
                TempData["Success"] = "Categoría creada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (DuplicateNameException ex)
            {
                ModelState.AddModelError("Nombre", ex.Message);
                return View(categoriaVM);
            }
            catch (Exception)
            {
                TempData["Error"] = "Ocurrió un error al crear la categoría.";
                return View(categoriaVM);
            }
        }

        // GET: Categoria/Edit/5
        [HttpGet]
        public async Task<ActionResult> Edit(int id)
        {
            try
            {
                var response = await _categoriaService.ObtenerPorIdAsync(id);
                var viewModel = _mapper.Map<CategoriaEditViewModel>(response.Data);
                return View(viewModel);
            }
            catch (NotFoundException)
            {
                TempData["Error"] = "La categoría no existe.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Categoria/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, CategoriaEditViewModel categoriaVM)
        {
            if (id != categoriaVM.Id)
            {
                TempData["Error"] = "Id de categoría inválido.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                return View(categoriaVM);
            }

            try
            {
                var categoriaDTO = _mapper.Map<CategoriaProductoUpdateDTO>(categoriaVM);
                await _categoriaService.ActualizarAsync(categoriaDTO);
                TempData["Success"] = "Categoría actualizada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (NotFoundException)
            {
                TempData["Error"] = "La categoría no existe.";
                return RedirectToAction(nameof(Index));
            }
            catch (DuplicateNameException ex)
            {
                ModelState.AddModelError("Nombre", ex.Message);
                return View(categoriaVM);
            }
        }

        // GET: Categoria/Delete/5
        [HttpGet]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var response = await _categoriaService.ObtenerPorIdAsync(id);
                var viewModel = _mapper.Map<CategoriaIndexViewModel>(response.Data);
                return View(viewModel);
            }
            catch (NotFoundException)
            {
                TempData["Error"] = "La categoría no existe.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Categoria/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _categoriaService.EliminarAsync(id);
                TempData["Success"] = "Categoría eliminada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (NotFoundException)
            {
                TempData["Error"] = "La categoría no existe.";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
