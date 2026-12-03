// Código generado con apoyo de IA (Claude, Anthropic). Revisado y explicado por el equipo.
// Modificaciones del equipo: [completar con sus cambios]
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BibliotecaEscolar.ViewModels
{
    public class HistorialViewModel
    {
        public int UsuarioId { get; set; }
        public string NombreUsuario { get; set; }
        public List<SelectListItem> Usuarios { get; set; } = new List<SelectListItem>();
        public List<PrestamoListaViewModel> Prestamos { get; set; } = new List<PrestamoListaViewModel>();
    }
}
