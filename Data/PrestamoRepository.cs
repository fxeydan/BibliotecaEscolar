// Código generado con apoyo de IA (Claude, Anthropic). Revisado y explicado por el equipo.
// Modificaciones del equipo: [completar con sus cambios]
using BibliotecaEscolar.Models;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaEscolar.Data
{
    public interface IPrestamoRepository
    {
        List<Prestamo> ObtenerTodos();
        List<Prestamo> ObtenerPorUsuario(int usuarioId);
        Prestamo ObtenerPorId(int id);
        int ContarActivosPorLibro(int libroId);
        bool ExisteActivo(int libroId, int usuarioId);
        bool LibroTienePrestamos(int libroId);
        bool UsuarioTienePrestamos(int usuarioId);
        List<KeyValuePair<int, int>> ObtenerConteoPorLibro(int top);
        void Agregar(Prestamo prestamo);
        void Guardar();
    }

    public class PrestamoRepository : IPrestamoRepository
    {
        private readonly BibliotecaContext _contexto;

        public PrestamoRepository(BibliotecaContext contexto)
        {
            _contexto = contexto;
        }

        public List<Prestamo> ObtenerTodos()
        {
            return _contexto.Prestamos
                .Include(p => p.Libro)
                .Include(p => p.Usuario)
                .OrderByDescending(p => p.FechaPrestamo)
                .ToList();
        }

        public List<Prestamo> ObtenerPorUsuario(int usuarioId)
        {
            return _contexto.Prestamos
                .Include(p => p.Libro)
                .Include(p => p.Usuario)
                .Where(p => p.UsuarioId == usuarioId)
                .OrderByDescending(p => p.FechaPrestamo)
                .ToList();
        }

        public Prestamo ObtenerPorId(int id)
        {
            return _contexto.Prestamos
                .Include(p => p.Libro)
                .Include(p => p.Usuario)
                .FirstOrDefault(p => p.Id == id);
        }

        // Préstamos activos = los que todavía no tienen fecha de devolución real.
        public int ContarActivosPorLibro(int libroId)
        {
            return _contexto.Prestamos.Count(p => p.LibroId == libroId && p.FechaDevolucionReal == null);
        }

        public bool ExisteActivo(int libroId, int usuarioId)
        {
            return _contexto.Prestamos.Any(p => p.LibroId == libroId && p.UsuarioId == usuarioId && p.FechaDevolucionReal == null);
        }

        public bool LibroTienePrestamos(int libroId)
        {
            return _contexto.Prestamos.Any(p => p.LibroId == libroId);
        }

        public bool UsuarioTienePrestamos(int usuarioId)
        {
            return _contexto.Prestamos.Any(p => p.UsuarioId == usuarioId);
        }

        // Devuelve pares (LibroId, cantidad de préstamos) ordenados de mayor a menor.
        public List<KeyValuePair<int, int>> ObtenerConteoPorLibro(int top)
        {
            var conteos = _contexto.Prestamos
                .GroupBy(p => p.LibroId)
                .Select(g => new { LibroId = g.Key, Total = g.Count() })
                .OrderByDescending(x => x.Total)
                .Take(top)
                .ToList();

            return conteos.Select(x => new KeyValuePair<int, int>(x.LibroId, x.Total)).ToList();
        }

        public void Agregar(Prestamo prestamo)
        {
            _contexto.Prestamos.Add(prestamo);
        }

        public void Guardar()
        {
            _contexto.SaveChanges();
        }
    }
}
