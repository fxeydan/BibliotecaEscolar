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
    public class ReportesController : Controller
    {
        private readonly LibroService _libros;
        private readonly UsuarioService _usuarios;
        private readonly PrestamoService _prestamos;

        public ReportesController(LibroService libros, UsuarioService usuarios, PrestamoService prestamos)
        {
            _libros = libros;
            _usuarios = usuarios;
            _prestamos = prestamos;
        }

        // Consulta 1: libros con ejemplares disponibles.
        public IActionResult Disponibles()
        {
            return View(_libros.ListarDisponibles());
        }

        // Consulta 2: historial de préstamos de un usuario.
        public IActionResult Historial(int usuarioId = 0)
        {
            var vm = new HistorialViewModel
            {
                UsuarioId = usuarioId,
                Usuarios = _usuarios.Listar(null)
                    .Select(u => new SelectListItem(u.Nombre + " (" + u.Cedula + ")", u.Id.ToString(), u.Id == usuarioId))
                    .ToList()
            };

            if (usuarioId > 0)
            {
                UsuarioViewModel usuario = _usuarios.ObtenerPorId(usuarioId);
                if (usuario == null)
                {
                    TempData["Error"] = "El usuario seleccionado no existe.";
                    return RedirectToAction(nameof(Historial));
                }
                vm.NombreUsuario = usuario.Nombre;
                vm.Prestamos = _prestamos.HistorialPorUsuario(usuarioId);
            }
            return View(vm);
        }

        // Consulta 3: los 10 libros más prestados.
        public IActionResult MasPrestados()
        {
            return View(_prestamos.LibrosMasPrestados(10));
        }
    }
}
