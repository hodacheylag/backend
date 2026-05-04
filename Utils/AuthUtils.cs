using System.Security.Cryptography;
using System.Text;

namespace backend.Utils
{
    public static class AuthUtils
    {
        public static string GetHash(string password)
        {
            using var sha256 = SHA256.Create();

            var bytes = Encoding.UTF8.GetBytes(password);
            var hashBytes = sha256.ComputeHash(bytes);

            return Convert.ToBase64String(hashBytes);
        }

        public static bool VerifyPassword(string enteredPassword, string storedHash)
        {
            var enteredHash = GetHash(enteredPassword);

            return enteredHash == storedHash;
        }
    }
}