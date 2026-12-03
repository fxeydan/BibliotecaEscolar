// Código generado con apoyo de IA (Claude, Anthropic). Revisado y explicado por el equipo.
// Modificaciones del equipo: [completar con sus cambios]
using BibliotecaEscolar.Services;
using BibliotecaEscolar.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaEscolar.Controllers
{
    [Authorize]
    public class LibrosController : Controller
    {
        private readonly LibroService _servicio;

        public LibrosController(LibroService servicio)
        {
            _servicio = servicio;
        }

        public IActionResult Index(string buscar)
        {
            ViewData["Buscar"] = buscar;
            return View(_servicio.Listar(buscar));
        }

        public IActionResult Crear()
        {
            return View(new LibroViewModel { CantidadTotal = 1 });
        }

        [HttpPost]
        public IActionResult Crear(LibroViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            Resultado resultado = _servicio.Crear(vm);
            if (!resultado.Exito)
            {
                ModelState.AddModelError("", resultado.Mensaje);
                return View(vm);
            }

            TempData["Exito"] = resultado.Mensaje;
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Editar(int id)
        {
            LibroViewModel vm = _servicio.ObtenerPorId(id);
            if (vm == null)
            {
                TempData["Error"] = "El libro solicitado no existe.";
                return RedirectToAction(nameof(Index));
            }
            return View(vm);
        }

        [HttpPost]
        public IActionResult Editar(LibroViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            Resultado resultado = _servicio.Actualizar(vm);
            if (!resultado.Exito)
            {
                ModelState.AddModelError("", resultado.Mensaje);
                return View(vm);
            }

            TempData["Exito"] = resultado.Mensaje;
            return RedirectToAction(nameof(Index));
        }

        // Pantalla de confirmación antes de borrar.
        public IActionResult Eliminar(int id)
        {
            LibroViewModel vm = _servicio.ObtenerPorId(id);
            if (vm == null)
            {
                TempData["Error"] = "El libro solicitado no existe.";
                return RedirectToAction(nameof(Index));
            }
            return View(vm);
        }

        [HttpPost, ActionName("Eliminar")]
        public IActionResult EliminarConfirmado(int id)
        {
            Resultado resultado = _servicio.Eliminar(id);
            if (resultado.Exito)
            {
                TempData["Exito"] = resultado.Mensaje;
            }
            else
            {
                TempData["Error"] = resultado.Mensaje;
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
