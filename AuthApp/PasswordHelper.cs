using System;
using System.Security.Cryptography;
using System.Text;

namespace AuthApp
{
    public static class PasswordHelper
    {
        // Метод для создания соли
        public static string GenerateSalt()
        {
            byte[] saltBytes = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(saltBytes);
            }
            return Convert.ToBase64String(saltBytes);
        }

        // Метод для хеширования пароля с солью
        public static string HashPassword(string password, string salt)
        {
            using (var sha256 = SHA256.Create())
            {
                // Комбинируем пароль и соль
                string passwordWithSalt = password + salt;
                byte[] hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(passwordWithSalt));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        // Метод для проверки пароля
        public static bool VerifyPassword(string password, string salt, string hashedPassword)
        {
            string newHash = HashPassword(password, salt);
            return newHash == hashedPassword;
        }
    }
}
