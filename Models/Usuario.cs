// Código generado con apoyo de IA (Claude, Anthropic). Revisado y explicado por el equipo.
// Modificaciones del equipo: [completar con sus cambios]
namespace BibliotecaEscolar.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Cedula { get; set; }
        public string Correo { get; set; }
        public TipoUsuario Tipo { get; set; }

        public List<Prestamo> Prestamos { get; set; } = new List<Prestamo>();
    }
}
