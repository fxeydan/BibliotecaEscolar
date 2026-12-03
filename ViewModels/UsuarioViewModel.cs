// Código generado con apoyo de IA (Claude, Anthropic). Revisado y explicado por el equipo.
// Modificaciones del equipo: [completar con sus cambios]
using System.ComponentModel.DataAnnotations;
using BibliotecaEscolar.Models;

namespace BibliotecaEscolar.ViewModels
{
    public class UsuarioViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "La cédula es obligatoria.")]
        [RegularExpression(@"^[0-9]{9,12}$", ErrorMessage = "La cédula debe tener solo números (entre 9 y 12 dígitos).")]
        [Display(Name = "Cédula")]
        public string Cedula { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
        [StringLength(120)]
        public string Correo { get; set; }

        [Display(Name = "Tipo de usuario")]
        public TipoUsuario Tipo { get; set; }
    }
}
