// Código generado con apoyo de IA (Claude, Anthropic). Revisado y explicado por el equipo.
// Modificaciones del equipo: [completar con sus cambios]
using BibliotecaEscolar.Services;
using BibliotecaEscolar.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BibliotecaEscolar.Controllers
{
    [Authorize]
    public class PrestamosController : Controller
    {
        private readonly PrestamoService _prestamos;
        private readonly LibroService _libros;
        private readonly UsuarioService _usuarios;

        public PrestamosController(PrestamoService prestamos, LibroService libros, UsuarioService usuarios)
        {
            _prestamos = prestamos;
            _libros = libros;
            _usuarios = usuarios;
        }

        public IActionResult Index()
        {
            return View(_prestamos.Listar());
        }

        public IActionResult Crear()
        {
            var vm = new PrestamoViewModel();
            CargarListas(vm);
            return View(vm);
        }

        [HttpPost]
        public IActionResult Crear(PrestamoViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                CargarListas(vm);
                return View(vm);
            }

            Resultado resultado = _prestamos.Registrar(vm);
            if (!resultado.Exito)
            {
                ModelState.AddModelError("", resultado.Mensaje);
                CargarListas(vm);
                return View(vm);
            }

            TempData["Exito"] = resultado.Mensaje;
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Devolver(int id)
        {
            Resultado resultado = _prestamos.Devolver(id);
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

        // Llena los desplegables de usuarios y de libros disponibles.
        private void CargarListas(PrestamoViewModel vm)
        {
            vm.Usuarios = _usuarios.Listar(null)
                .Select(u => new SelectListItem(u.Nombre + " (" + u.Cedula + ")", u.Id.ToString()))
                .ToList();
            vm.Libros = _libros.ListarDisponibles()
                .Select(l => new SelectListItem(l.Titulo + " — disponibles: " + l.CantidadDisponible, l.Id.ToString()))
                .ToList();
        }
    }
}
