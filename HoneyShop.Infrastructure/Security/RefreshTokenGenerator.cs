using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace HoneyShop.Infrastructure.Security
{
    public static class RefreshTokenGenerator
    {
        public static string GenerateRawToken()
        {
            // 64 bytes => dài và khó đoán
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        }

        public static string HashToken(string rawToken)
        {
            // Lưu hash trong DB (không lưu raw)
            using var sha = SHA256.Create();
            var bytes = System.Text.Encoding.UTF8.GetBytes(rawToken);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }

}
