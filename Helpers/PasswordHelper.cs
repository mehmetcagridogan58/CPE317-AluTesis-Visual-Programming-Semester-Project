using System.Security.Cryptography;

namespace AluminyumTesisi.Helpers
{
    // Şifreler düz metin olarak saklanmaz: PBKDF2 (SHA256) + rastgele salt.
    // Login formu da şifre kontrolünde aynı VerifyPassword metodunu kullanmalı.
    public static class PasswordHelper
    {
        private const int Iterations = 100_000;
        private const int KeySize = 32;

        public static string CreateSalt()
        {
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(16));
        }

        public static string HashPassword(string password, string salt)
        {
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password, Convert.FromBase64String(salt), Iterations, HashAlgorithmName.SHA256, KeySize);
            return Convert.ToBase64String(hash);
        }

        public static bool VerifyPassword(string password, string salt, string storedHash)
        {
            return HashPassword(password, salt) == storedHash;
        }
    }
}
