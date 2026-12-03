// Código generado con apoyo de IA (Claude, Anthropic). Revisado y explicado por el equipo.
// Modificaciones del equipo: [completar con sus cambios]
namespace BibliotecaEscolar.Models
{
    public class Prestamo
    {
        public int Id { get; set; }
        public int LibroId { get; set; }
        public int UsuarioId { get; set; }
        public DateTime FechaPrestamo { get; set; }
        public DateTime FechaDevolucionEsperada { get; set; }
        // Es null mientras el libro no ha sido devuelto.
        public DateTime? FechaDevolucionReal { get; set; }

        public Libro Libro { get; set; }
        public Usuario Usuario { get; set; }
    }
}
