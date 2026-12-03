// Código generado con apoyo de IA (Claude, Anthropic). Revisado y explicado por el equipo.
// Modificaciones del equipo: [completar con sus cambios]
using System.Security.Cryptography;

namespace BibliotecaEscolar.Helpers
{
    // Las contraseñas nunca se guardan en texto plano: se guarda un hash PBKDF2 con una sal aleatoria por usuario.
    public static class SeguridadHelper
    {
        private const int Iteraciones = 100000;

        public static string GenerarSalt()
        {
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(16));
        }

        public static string HashClave(string clave, string saltBase64)
        {
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                clave,
                Convert.FromBase64String(saltBase64),
                Iteraciones,
                HashAlgorithmName.SHA256,
                32);
            return Convert.ToBase64String(hash);
        }

        public static bool VerificarClave(string clave, string saltBase64, string hashGuardado)
        {
            byte[] calculado = Convert.FromBase64String(HashClave(clave, saltBase64));
            byte[] guardado = Convert.FromBase64String(hashGuardado);
            return CryptographicOperations.FixedTimeEquals(calculado, guardado);
        }
    }
}
