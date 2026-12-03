// Código generado con apoyo de IA (Claude, Anthropic). Revisado y explicado por el equipo.
// Modificaciones del equipo: [completar con sus cambios]
using BibliotecaEscolar.Data;
using BibliotecaEscolar.Models;
using BibliotecaEscolar.ViewModels;

namespace BibliotecaEscolar.Services
{
    public class LibroService
    {
        private readonly ILibroRepository _libros;
        private readonly IPrestamoRepository _prestamos;
        private readonly ILogger<LibroService> _logger;

        public LibroService(ILibroRepository libros, IPrestamoRepository prestamos, ILogger<LibroService> logger)
        {
            _libros = libros;
            _prestamos = prestamos;
            _logger = logger;
        }

        public List<LibroViewModel> Listar(string buscar)
        {
            return _libros.ObtenerTodos(buscar).Select(ConvertirAViewModel).ToList();
        }

        public List<LibroViewModel> ListarDisponibles()
        {
            return _libros.ObtenerDisponibles().Select(ConvertirAViewModel).ToList();
        }

        public LibroViewModel ObtenerPorId(int id)
        {
            Libro libro = _libros.ObtenerPorId(id);
            return libro == null ? null : ConvertirAViewModel(libro);
        }

        public Resultado Crear(LibroViewModel vm)
        {
            try
            {
                string isbn = vm.Isbn.Trim();
                if (_libros.ExisteIsbn(isbn, 0))
                {
                    return Resultado.Error("Ya existe un libro registrado con ese ISBN.");
                }

                var libro = new Libro
                {
                    Titulo = vm.Titulo.Trim(),
                    Autor = vm.Autor.Trim(),
                    Isbn = isbn,
                    Categoria = vm.Categoria.Trim(),
                    CantidadTotal = vm.CantidadTotal,
                    CantidadDisponible = vm.CantidadTotal // Al crear, todos los ejemplares están disponibles.
                };
                _libros.Agregar(libro);
                _libros.Guardar();
                return Resultado.Ok("El libro se registró correctamente.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear el libro");
                return Resultado.Error("No se pudo registrar el libro. Intente de nuevo.");
            }
        }

        public Resultado Actualizar(LibroViewModel vm)
        {
            try
            {
                Libro libro = _libros.ObtenerPorId(vm.Id);
                if (libro == null)
                {
                    return Resultado.Error("El libro que intenta editar no existe.");
                }

                string isbn = vm.Isbn.Trim();
                if (_libros.ExisteIsbn(isbn, vm.Id))
                {
                    return Resultado.Error("Ya existe otro libro registrado con ese ISBN.");
                }

                // La cantidad total no puede ser menor a los ejemplares que están prestados ahora.
                int prestados = _prestamos.ContarActivosPorLibro(libro.Id);
                if (vm.CantidadTotal < prestados)
                {
                    return Resultado.Error("La cantidad total no puede ser menor a los " + prestados + " ejemplar(es) que están prestados actualmente.");
                }

                libro.Titulo = vm.Titulo.Trim();
                libro.Autor = vm.Autor.Trim();
                libro.Isbn = isbn;
                libro.Categoria = vm.Categoria.Trim();
                libro.CantidadTotal = vm.CantidadTotal;
                libro.CantidadDisponible = vm.CantidadTotal - prestados;
                _libros.Guardar();
                return Resultado.Ok("El libro se actualizó correctamente.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar el libro");
                return Resultado.Error("No se pudo actualizar el libro. Intente de nuevo.");
            }
        }

        public Resultado Eliminar(int id)
        {
            try
            {
                Libro libro = _libros.ObtenerPorId(id);
                if (libro == null)
                {
                    return Resultado.Error("El libro que intenta eliminar no existe.");
                }

                if (_prestamos.LibroTienePrestamos(id))
                {
                    return Resultado.Error("No se puede eliminar el libro porque tiene préstamos registrados.");
                }

                _libros.Eliminar(libro);
                _libros.Guardar();
                return Resultado.Ok("El libro se eliminó correctamente.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar el libro");
                return Resultado.Error("No se pudo eliminar el libro. Intente de nuevo.");
            }
        }

        private static LibroViewModel ConvertirAViewModel(Libro libro)
        {
            return new LibroViewModel
            {
                Id = libro.Id,
                Titulo = libro.Titulo,
                Autor = libro.Autor,
                Isbn = libro.Isbn,
                Categoria = libro.Categoria,
                CantidadTotal = libro.CantidadTotal,
                CantidadDisponible = libro.CantidadDisponible
            };
        }
    }
}
