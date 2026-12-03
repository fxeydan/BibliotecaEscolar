// Código generado con apoyo de IA (Claude, Anthropic). Revisado y explicado por el equipo.
// Modificaciones del equipo: [completar con sus cambios]
using System.ComponentModel.DataAnnotations;

namespace BibliotecaEscolar.ViewModels
{
    public class LibroViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El título es obligatorio.")]
        [StringLength(150, ErrorMessage = "El título no puede superar los 150 caracteres.")]
        [Display(Name = "Título")]
        public string Titulo { get; set; }

        [Required(ErrorMessage = "El autor es obligatorio.")]
        [StringLength(100, ErrorMessage = "El autor no puede superar los 100 caracteres.")]
        public string Autor { get; set; }

        [Required(ErrorMessage = "El ISBN es obligatorio.")]
        [RegularExpression(@"^[0-9\-]{10,17}$", ErrorMessage = "El ISBN solo puede tener números y guiones (entre 10 y 17 caracteres).")]
        [Display(Name = "ISBN")]
        public string Isbn { get; set; }

        [Required(ErrorMessage = "La categoría es obligatoria.")]
        [StringLength(60, ErrorMessage = "La categoría no puede superar los 60 caracteres.")]
        [Display(Name = "Categoría")]
        public string Categoria { get; set; }

        [Range(1, 1000, ErrorMessage = "La cantidad total debe estar entre 1 y 1000.")]
        [Display(Name = "Cantidad total")]
        public int CantidadTotal { get; set; }

        [Display(Name = "Cantidad disponible")]
        public int CantidadDisponible { get; set; }
    }
}
