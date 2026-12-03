// Código generado con apoyo de IA (Claude, Anthropic). Revisado y explicado por el equipo.
// Modificaciones del equipo: [completar con sus cambios]
using BibliotecaEscolar.Data;
using BibliotecaEscolar.Helpers;
using BibliotecaEscolar.Models;

namespace BibliotecaEscolar.Services
{
    public class AuthService
    {
        private readonly IBibliotecarioRepository _bibliotecarios;
        private readonly ILogger<AuthService> _logger;

        public AuthService(IBibliotecarioRepository bibliotecarios, ILogger<AuthService> logger)
        {
            _bibliotecarios = bibliotecarios;
            _logger = logger;
        }

        // Devuelve el bibliotecario si las credenciales son correctas; si no, null.
        public Bibliotecario Validar(string correo, string clave)
        {
            try
            {
                Bibliotecario bibliotecario = _bibliotecarios.ObtenerPorCorreo(correo.Trim());
                if (bibliotecario == null)
                {
                    return null;
                }

                bool correcta = SeguridadHelper.VerificarClave(clave, bibliotecario.Salt, bibliotecario.ClaveHash);
                return correcta ? bibliotecario : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al validar credenciales");
                return null;
            }
        }
    }
}
