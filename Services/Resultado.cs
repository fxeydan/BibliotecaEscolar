// Código generado con apoyo de IA (Claude, Anthropic). Revisado y explicado por el equipo.
// Modificaciones del equipo: [completar con sus cambios]
namespace BibliotecaEscolar.Services
{
    // Resultado de una operación de negocio: indica si salió bien y el mensaje que se muestra al usuario.
    public class Resultado
    {
        public bool Exito { get; private set; }
        public string Mensaje { get; private set; }

        public static Resultado Ok(string mensaje)
        {
            return new Resultado { Exito = true, Mensaje = mensaje };
        }

        public static Resultado Error(string mensaje)
        {
            return new Resultado { Exito = false, Mensaje = mensaje };
        }
    }
}
