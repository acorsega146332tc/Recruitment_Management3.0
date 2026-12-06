using System.Security.Cryptography;
using System.Text;
namespace CallCenterATS.Helpers
{
    public static class PasswordHasher
    {
        public static string Hash(string value)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(value));
                var result = new StringBuilder();
                foreach (byte b in bytes) result.Append(b.ToString("x2"));
                return result.ToString().ToUpperInvariant();
            }
        }
    }
}
