using System.Security.Cryptography;
using System.Text;

namespace WebAPI.Helper
{
    public class AppHelper
    {
        private const int Iterations = 100_000;

        public static string GetUnique8ByteKey()
        {
            try
            {
                const int size = 8; // 8 bytes = 8 characters
                const string validChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";
                char[] chars = validChars.ToCharArray();
                byte[] data = new byte[size];

                RandomNumberGenerator.Fill(data);

                StringBuilder result = new StringBuilder(size);
                foreach (byte b in data)
                {
                    result.Append(chars[b % chars.Length]);
                }

                return result.ToString();
            }
            catch
            {
                return string.Empty;
            }
        }
        public static (byte[] Hash, byte[] Salt) HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA512);
            byte[] hash = pbkdf2.GetBytes(64);
            return (hash, salt);
        }

        public static bool VerifyPassword(string password, byte[] storedHash, byte[] storedSalt)
        {
            using var pbkdf2 = new Rfc2898DeriveBytes(password, storedSalt, Iterations, HashAlgorithmName.SHA512);
            var computed = pbkdf2.GetBytes(64);
            return computed.SequenceEqual(storedHash);
        }

    }
}
