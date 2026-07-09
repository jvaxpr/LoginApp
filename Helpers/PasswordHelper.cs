using System.Security.Cryptography;
using System.Text;

namespace LoginApp.Helpers
{
    /// <summary>
    /// Helper simple para el hashing de contraseñas con SHA-256.
    /// NOTA: para un entorno productivo real se recomienda usar
    /// ASP.NET Core Identity (PasswordHasher&lt;T&gt;) o BCrypt.Net, que
    /// añaden "salt" automático por usuario. Se implementa SHA-256 aquí
    /// para mantener el proyecto de la prueba sin dependencias externas.
    /// </summary>
    public static class PasswordHelper
    {
        public static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            var sb = new StringBuilder();
            foreach (byte b in bytes)
                sb.Append(b.ToString("x2"));
            return sb.ToString();
        }

        public static bool VerifyPassword(string passwordIngresada, string hashAlmacenado)
        {
            string hashIngresado = HashPassword(passwordIngresada);
            return hashIngresado.Equals(hashAlmacenado, System.StringComparison.OrdinalIgnoreCase);
        }
    }
}
