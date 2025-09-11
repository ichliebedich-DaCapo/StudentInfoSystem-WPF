using System;
using System.Security.Cryptography;
using System.Text;

namespace StudentInfoSystem.Core.Utils
{
    public static class SecurityHelper
    {
        // 生成盐值
        public static string GenerateSalt()
        {
            byte[] saltBytes = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(saltBytes);
            }
            return Convert.ToBase64String(saltBytes);
        }

        // 使用PBKDF2算法哈希密码
        public static string HashPassword(string password, string salt)
        {
            using (var deriveBytes = new Rfc2898DeriveBytes(password, Encoding.UTF8.GetBytes(salt), 10000))
            {
                byte[] hash = deriveBytes.GetBytes(20); // 20 bytes hash
                return Convert.ToBase64String(hash);
            }
        }

        // 验证密码
        public static bool VerifyPassword(string password, string salt, string storedHash)
        {
            string hashedPassword = HashPassword(password, salt);
            return hashedPassword == storedHash;
        }

        // 简单加密（用于记住密码功能）
        public static string SimpleEncrypt(string input)
        {
            // 这是一个简单的加密示例，实际应用中应使用更安全的加密方式
            byte[] inputBytes = Encoding.UTF8.GetBytes(input);
            for (int i = 0; i < inputBytes.Length; i++)
            {
                inputBytes[i] = (byte)(inputBytes[i] ^ 0x5A); // 简单的XOR加密
            }
            return Convert.ToBase64String(inputBytes);
        }

        // 简单解密
        public static string SimpleDecrypt(string input)
        {
            try
            {
                byte[] inputBytes = Convert.FromBase64String(input);
                for (int i = 0; i < inputBytes.Length; i++)
                {
                    inputBytes[i] = (byte)(inputBytes[i] ^ 0x5A); // 简单的XOR解密
                }
                return Encoding.UTF8.GetString(inputBytes);
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}