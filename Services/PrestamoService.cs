// Código generado con apoyo de IA (Claude, Anthropic). Revisado y explicado por el equipo.
// Modificaciones del equipo: [completar con sus cambios]
using BibliotecaEscolar.Data;
using BibliotecaEscolar.Models;
using BibliotecaEscolar.ViewModels;

namespace BibliotecaEscolar.Services
{
    public class PrestamoService
    {
        private const int DiasMaximosPrestamo = 30;

        private readonly IPrestamoRepository _prestamos;
        private readonly ILibroRepository _libros;
        private readonly IUsuarioRepository _usuarios;
        private readonly ILogger<PrestamoService> _logger;

        public PrestamoService(IPrestamoRepository prestamos, ILibroRepository libros, IUsuarioRepository usuarios, ILogger<PrestamoService> logger)
        {
            _prestamos = prestamos;
            _libros = libros;
            _usuarios = usuarios;
            _logger = logger;
        }

        public List<PrestamoListaViewModel> Listar()
        {
            return _prestamos.ObtenerTodos().Select(ConvertirAViewModel).ToList();
        }

        public List<PrestamoListaViewModel> HistorialPorUsuario(int usuarioId)
        {
            return _prestamos.ObtenerPorUsuario(usuarioId).Select(ConvertirAViewModel).ToList();
        }

        public List<LibroMasPrestadoViewModel> LibrosMasPrestados(int top)
        {
            List<KeyValuePair<int, int>> conteos = _prestamos.ObtenerConteoPorLibro(top);
            List<Libro> libros = _libros.ObtenerPorIds(conteos.Select(c => c.Key).ToList());

            var resultado = new List<LibroMasPrestadoViewModel>();
            foreach (var conteo in conteos)
            {
                Libro libro = libros.FirstOrDefault(l => l.Id == conteo.Key);
                if (libro != null)
                {
                    resultado.Add(new LibroMasPrestadoViewModel
                    {
                        Titulo = libro.Titulo,
                        Autor = libro.Autor,
                        Categoria = libro.Categoria,
                        TotalPrestamos = conteo.Value
                    });
                }
            }
            return resultado;
        }

        public Resultado Registrar(PrestamoViewModel vm)
        {
            try
            {
                Libro libro = _libros.ObtenerPorId(vm.LibroId);
                if (libro == null)
                {
                    return Resultado.Error("El libro seleccionado no existe.");
                }

                Usuario usuario = _usuarios.ObtenerPorId(vm.UsuarioId);
                if (usuario == null)
                {
                    return Resultado.Error("El usuario seleccionado no existe.");
                }

                // Regla de negocio principal: no se presta un libro sin ejemplares disponibles.
                if (libro.CantidadDisponible <= 0)
                {
                    return Resultado.Error("No hay ejemplares disponibles del libro \"" + libro.Titulo + "\".");
                }

                DateTime fechaEsperada = vm.FechaDevolucionEsperada.Date;
                if (fechaEsperada < DateTime.Today)
                {
                    return Resultado.Error("La fecha de devolución no puede ser anterior a hoy.");
                }
                if (fechaEsperada > DateTime.Today.AddDays(DiasMaximosPrestamo))
                {
                    return Resultado.Error("El préstamo no puede durar más de " + DiasMaximosPrestamo + " días.");
                }

                if (_prestamos.ExisteActivo(libro.Id, usuario.Id))
                {
                    return Resultado.Error("Este usuario ya tiene prestado ese libro y aún no lo ha devuelto.");
                }

                var prestamo = new Prestamo
                {
                    LibroId = libro.Id,
                    UsuarioId = usuario.Id,
                    FechaPrestamo = DateTime.Now,
                    FechaDevolucionEsperada = fechaEsperada
                };

                // El libro y el préstamo comparten el mismo contexto: un solo Guardar() los guarda juntos o ninguno.
                libro.CantidadDisponible--;
                _prestamos.Agregar(prestamo);
                _prestamos.Guardar();
                return Resultado.Ok("Préstamo registrado: \"" + libro.Titulo + "\" para " + usuario.Nombre + ".");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al registrar el préstamo");
                return Resultado.Error("No se pudo registrar el préstamo. Intente de nuevo.");
            }
        }

        public Resultado Devolver(int prestamoId)
        {
            try
            {
                Prestamo prestamo = _prestamos.ObtenerPorId(prestamoId);
                if (prestamo == null)
                {
                    return Resultado.Error("El préstamo no existe.");
                }

                if (prestamo.FechaDevolucionReal != null)
                {
                    return Resultado.Error("Este libro ya había sido devuelto.");
                }

                prestamo.FechaDevolucionReal = DateTime.Now;
                prestamo.Libro.CantidadDisponible++;
                _prestamos.Guardar();
                return Resultado.Ok("Devolución registrada: \"" + prestamo.Libro.Titulo + "\" vuelve a estar disponible.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al registrar la devolución");
                return Resultado.Error("No se pudo registrar la devolución. Intente de nuevo.");
            }
        }

        private static PrestamoListaViewModel ConvertirAViewModel(Prestamo p)
        {
            string estado;
            if (p.FechaDevolucionReal != null)
            {
                estado = "Devuelto";
            }
            else if (p.FechaDevolucionEsperada.Date < DateTime.Today)
            {
                estado = "Vencido";
            }
            else
            {
                estado = "Activo";
            }

            return new PrestamoListaViewModel
            {
                Id = p.Id,
                Libro = p.Libro.Titulo,
                Usuario = p.Usuario.Nombre,
                FechaPrestamo = p.FechaPrestamo,
                FechaDevolucionEsperada = p.FechaDevolucionEsperada,
                FechaDevolucionReal = p.FechaDevolucionReal,
                Estado = estado
            };
        }
    }
}
