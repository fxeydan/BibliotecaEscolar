// Código generado con apoyo de IA (Claude, Anthropic). Revisado y explicado por el equipo.
// Modificaciones del equipo: [completar con sus cambios]
namespace BibliotecaEscolar.ViewModels
{
    // Una fila de la lista de préstamos o del historial.
    public class PrestamoListaViewModel
    {
        public int Id { get; set; }
        public string Libro { get; set; }
        public string Usuario { get; set; }
        public DateTime FechaPrestamo { get; set; }
        public DateTime FechaDevolucionEsperada { get; set; }
        public DateTime? FechaDevolucionReal { get; set; }
        // "Activo", "Vencido" o "Devuelto".
        public string Estado { get; set; }
    }
}
