// Código generado con apoyo de IA (Claude, Anthropic). Revisado y explicado por el equipo.
// Modificaciones del equipo: [completar con sus cambios]
using BibliotecaEscolar.Models;

namespace BibliotecaEscolar.Data
{
    public interface IBibliotecarioRepository
    {
        Bibliotecario ObtenerPorCorreo(string correo);
    }

    public class BibliotecarioRepository : IBibliotecarioRepository
    {
        private readonly BibliotecaContext _contexto;

        public BibliotecarioRepository(BibliotecaContext contexto)
        {
            _contexto = contexto;
        }

        public Bibliotecario ObtenerPorCorreo(string correo)
        {
            return _contexto.Bibliotecarios.FirstOrDefault(b => b.Correo == correo);
        }
    }
}
