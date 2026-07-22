using System.Threading.Tasks;
using AutoMapper;
using inaApp.Common.Exception;
using inaApp.Common.Interface;
using inaApp.DTOs.Cliente;
using InaApp.ProyectoINAApp.Models.Cliente;
using Microsoft.AspNetCore.Mvc;

namespace InaApp.ProyectoINAApp.Controllers
{
    public class ClienteController : Controller
    {
        private readonly IGenericService<ClienteResponseDTO, ClienteCreateDTO, ClienteUpdateDTO> _clienteService;
        private readonly IMapper _mapper;

        public ClienteController(
            IGenericService<ClienteResponseDTO, ClienteCreateDTO, ClienteUpdateDTO> clienteService,
            IMapper mapper)
        {
            _clienteService = clienteService;
            _mapper = mapper;
        }

        // GET: Cliente
        public async Task<ActionResult> Index()
        {
            try
            {
                var lista = await _clienteService.ObtenerTodosAsync();
                var listaViewModel = _mapper.Map<List<ClienteIndexViewModel>>(lista.Data);
                return View(listaViewModel);
            }
            catch (NotFoundException)
            {
                ViewBag.Message = "No hay clientes disponibles.";
                return View(new List<ClienteIndexViewModel>());
            }
        }

        // GET: Cliente/Details/5
        public async Task<ActionResult> Details(int id)
        {
            try
            {
                var response = await _clienteService.ObtenerPorIdAsync(id);
                var viewModel = _mapper.Map<ClienteIndexViewModel>(response.Data);
                return View(viewModel);
            }
            catch (NotFoundException)
            {
                TempData["Error"] = "El cliente no existe.";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Cliente/Create
        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        // POST: Cliente/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(ClienteCreateViewModel clienteVM)
        {
            if (!ModelState.IsValid)
            {
                return View(clienteVM);
            }

            try
            {
                var clienteDTO = _mapper.Map<ClienteCreateDTO>(clienteVM);
                await _clienteService.CrearAsync(clienteDTO);
                TempData["Success"] = "Cliente creado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (DuplicateNameException ex)
            {
                ModelState.AddModelError("NumeroIdentificacion", ex.Message);
                return View(clienteVM);
            }
        }

        // GET: Cliente/Edit/5
        [HttpGet]
        public async Task<ActionResult> Edit(int id)
        {
            try
            {
                var response = await _clienteService.ObtenerPorIdAsync(id);
                var viewModel = _mapper.Map<ClienteEditViewModel>(response.Data);
                return View(viewModel);
            }
            catch (NotFoundException)
            {
                TempData["Error"] = "El cliente no existe.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Cliente/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, ClienteEditViewModel clienteVM)
        {
            if (id != clienteVM.Id)
            {
                TempData["Error"] = "Id de cliente inválido.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                return View(clienteVM);
            }

            try
            {
                var clienteDTO = _mapper.Map<ClienteUpdateDTO>(clienteVM);
                await _clienteService.ActualizarAsync(clienteDTO);
                TempData["Success"] = "Cliente actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (NotFoundException)
            {
                TempData["Error"] = "El cliente no existe.";
                return RedirectToAction(nameof(Index));
            }
            catch (DuplicateNameException ex)
            {
                ModelState.AddModelError("NumeroIdentificacion", ex.Message);
                return View(clienteVM);
            }
        }

        // GET: Cliente/Delete/5
        [HttpGet]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var response = await _clienteService.ObtenerPorIdAsync(id);
                var viewModel = _mapper.Map<ClienteIndexViewModel>(response.Data);
                return View(viewModel);
            }
            catch (NotFoundException)
            {
                TempData["Error"] = "El cliente no existe.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Cliente/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _clienteService.EliminarAsync(id);
                TempData["Success"] = "Cliente eliminado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (NotFoundException)
            {
                TempData["Error"] = "El cliente no existe.";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}