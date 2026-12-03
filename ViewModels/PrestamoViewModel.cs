// Código generado con apoyo de IA (Claude, Anthropic). Revisado y explicado por el equipo.
// Modificaciones del equipo: [completar con sus cambios]
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BibliotecaEscolar.ViewModels
{
    // Datos del formulario para registrar un préstamo.
    public class PrestamoViewModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un usuario.")]
        [Display(Name = "Usuario")]
        public int UsuarioId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un libro.")]
        [Display(Name = "Libro")]
        public int LibroId { get; set; }

        [Required(ErrorMessage = "La fecha de devolución es obligatoria.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de devolución esperada")]
        public DateTime FechaDevolucionEsperada { get; set; } = DateTime.Today.AddDays(7);

        // Listas para los desplegables del formulario (no se envían en el POST).
        public List<SelectListItem> Usuarios { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Libros { get; set; } = new List<SelectListItem>();
    }
}
