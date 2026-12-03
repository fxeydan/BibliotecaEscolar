// Código generado con apoyo de IA (Claude, Anthropic). Revisado y explicado por el equipo.
// Modificaciones del equipo: [completar con sus cambios]
using BibliotecaEscolar.Models;

namespace BibliotecaEscolar.Data
{
    public interface ILibroRepository
    {
        List<Libro> ObtenerTodos(string buscar);
        List<Libro> ObtenerDisponibles();
        List<Libro> ObtenerPorIds(List<int> ids);
        Libro ObtenerPorId(int id);
        bool ExisteIsbn(string isbn, int excluirId);
        void Agregar(Libro libro);
        void Eliminar(Libro libro);
        void Guardar();
    }

    public class LibroRepository : ILibroRepository
    {
        private readonly BibliotecaContext _contexto;

        public LibroRepository(BibliotecaContext contexto)
        {
            _contexto = contexto;
        }

        public List<Libro> ObtenerTodos(string buscar)
        {
            IQueryable<Libro> consulta = _contexto.Libros;
            if (!string.IsNullOrWhiteSpace(buscar))
            {
                buscar = buscar.Trim();
                consulta = consulta.Where(l => l.Titulo.Contains(buscar) || l.Autor.Contains(buscar) || l.Isbn.Contains(buscar));
            }
            return consulta.OrderBy(l => l.Titulo).ToList();
        }

        public List<Libro> ObtenerDisponibles()
        {
            return _contexto.Libros.Where(l => l.CantidadDisponible > 0).OrderBy(l => l.Titulo).ToList();
        }

        public List<Libro> ObtenerPorIds(List<int> ids)
        {
            return _contexto.Libros.Where(l => ids.Contains(l.Id)).ToList();
        }

        public Libro ObtenerPorId(int id)
        {
            return _contexto.Libros.FirstOrDefault(l => l.Id == id);
        }

        public bool ExisteIsbn(string isbn, int excluirId)
        {
            return _contexto.Libros.Any(l => l.Isbn == isbn && l.Id != excluirId);
        }

        // Agregar y Eliminar solo marcan el cambio; Guardar() lo envía a la base de datos.
        public void Agregar(Libro libro)
        {
            _contexto.Libros.Add(libro);
        }

        public void Eliminar(Libro libro)
        {
            _contexto.Libros.Remove(libro);
        }

        public void Guardar()
        {
            _contexto.SaveChanges();
        }
    }
}
