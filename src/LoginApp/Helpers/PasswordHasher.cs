using System.Security.Cryptography;
using System.Text;

namespace LoginApp.Helpers
{
    /// <summary>
    /// Simple SHA-256 password hasher. For a real production environment,
    /// prefer ASP.NET Core Identity's PasswordHasher&lt;T&gt; or BCrypt.Net,
    /// which add a per-user salt automatically.
    /// </summary>
    public static class PasswordHasher
    {
        public static string Hash(string password)
        {
            using var sha256 = SHA256.Create();
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            var builder = new StringBuilder();
            foreach (byte b in bytes)
                builder.Append(b.ToString("x2"));
            return builder.ToString();
        }

        public static bool Verify(string password, string storedHash) =>
            Hash(password).Equals(storedHash, System.StringComparison.OrdinalIgnoreCase);
    }
}
