// Código generado con apoyo de IA (Claude, Anthropic). Revisado y explicado por el equipo.
// Modificaciones del equipo: [completar con sus cambios]
namespace BibliotecaEscolar.Models
{
    // Persona que usa el sistema (inicia sesión). No confundir con Usuario, que es quien pide libros prestados.
    public class Bibliotecario
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Correo { get; set; }
        public string ClaveHash { get; set; }
        public string Salt { get; set; }
    }
}
