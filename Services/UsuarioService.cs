// Código generado con apoyo de IA (Claude, Anthropic). Revisado y explicado por el equipo.
// Modificaciones del equipo: [completar con sus cambios]
using BibliotecaEscolar.Data;
using BibliotecaEscolar.Models;
using BibliotecaEscolar.ViewModels;

namespace BibliotecaEscolar.Services
{
    public class UsuarioService
    {
        private readonly IUsuarioRepository _usuarios;
        private readonly IPrestamoRepository _prestamos;
        private readonly ILogger<UsuarioService> _logger;

        public UsuarioService(IUsuarioRepository usuarios, IPrestamoRepository prestamos, ILogger<UsuarioService> logger)
        {
            _usuarios = usuarios;
            _prestamos = prestamos;
            _logger = logger;
        }

        public List<UsuarioViewModel> Listar(string buscar)
        {
            return _usuarios.ObtenerTodos(buscar).Select(ConvertirAViewModel).ToList();
        }

        public UsuarioViewModel ObtenerPorId(int id)
        {
            Usuario usuario = _usuarios.ObtenerPorId(id);
            return usuario == null ? null : ConvertirAViewModel(usuario);
        }

        public Resultado Crear(UsuarioViewModel vm)
        {
            try
            {
                string cedula = vm.Cedula.Trim();
                if (_usuarios.ExisteCedula(cedula, 0))
                {
                    return Resultado.Error("Ya existe un usuario registrado con esa cédula.");
                }

                var usuario = new Usuario
                {
                    Nombre = vm.Nombre.Trim(),
                    Cedula = cedula,
                    Correo = vm.Correo.Trim(),
                    Tipo = vm.Tipo
                };
                _usuarios.Agregar(usuario);
                _usuarios.Guardar();
                return Resultado.Ok("El usuario se registró correctamente.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear el usuario");
                return Resultado.Error("No se pudo registrar el usuario. Intente de nuevo.");
            }
        }

        public Resultado Actualizar(UsuarioViewModel vm)
        {
            try
            {
                Usuario usuario = _usuarios.ObtenerPorId(vm.Id);
                if (usuario == null)
                {
                    return Resultado.Error("El usuario que intenta editar no existe.");
                }

                string cedula = vm.Cedula.Trim();
                if (_usuarios.ExisteCedula(cedula, vm.Id))
                {
                    return Resultado.Error("Ya existe otro usuario registrado con esa cédula.");
                }

                usuario.Nombre = vm.Nombre.Trim();
                usuario.Cedula = cedula;
                usuario.Correo = vm.Correo.Trim();
                usuario.Tipo = vm.Tipo;
                _usuarios.Guardar();
                return Resultado.Ok("El usuario se actualizó correctamente.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar el usuario");
                return Resultado.Error("No se pudo actualizar el usuario. Intente de nuevo.");
            }
        }

        public Resultado Eliminar(int id)
        {
            try
            {
                Usuario usuario = _usuarios.ObtenerPorId(id);
                if (usuario == null)
                {
                    return Resultado.Error("El usuario que intenta eliminar no existe.");
                }

                if (_prestamos.UsuarioTienePrestamos(id))
                {
                    return Resultado.Error("No se puede eliminar el usuario porque tiene préstamos registrados.");
                }

                _usuarios.Eliminar(usuario);
                _usuarios.Guardar();
                return Resultado.Ok("El usuario se eliminó correctamente.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar el usuario");
                return Resultado.Error("No se pudo eliminar el usuario. Intente de nuevo.");
            }
        }

        private static UsuarioViewModel ConvertirAViewModel(Usuario usuario)
        {
            return new UsuarioViewModel
            {
                Id = usuario.Id,
                Nombre = usuario.Nombre,
                Cedula = usuario.Cedula,
                Correo = usuario.Correo,
                Tipo = usuario.Tipo
            };
        }
    }
}
