using HoneyShop.Application.Interfaces.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace HoneyShop.Infrastructure.Security
{
    public class PasswordHasherPBKDF2 : IPasswordHasher
    {
        private const int SaltSize = 16;           // 128-bit
        private const int KeySize = 32;            // 256-bit
        private const int Iterations = 150_000;    // tăng lên nếu muốn (trade performance)

        public (string HashBase64, string SaltBase64) HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password is required.");

            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);

            byte[] key = Rfc2898DeriveBytes.Pbkdf2(
                password: password,
                salt: salt,
                iterations: Iterations,
                hashAlgorithm: HashAlgorithmName.SHA256,
                outputLength: KeySize
            );

            return (Convert.ToBase64String(key), Convert.ToBase64String(salt));
        }

        public bool Verify(string password, string hashBase64, string saltBase64)
        {
            if (string.IsNullOrWhiteSpace(password)) return false;

            byte[] salt = Convert.FromBase64String(saltBase64);
            byte[] expectedKey = Convert.FromBase64String(hashBase64);

            byte[] actualKey = Rfc2898DeriveBytes.Pbkdf2(
                password: password,
                salt: salt,
                iterations: Iterations,
                hashAlgorithm: HashAlgorithmName.SHA256,
                outputLength: expectedKey.Length
            );

            return CryptographicOperations.FixedTimeEquals(actualKey, expectedKey);
        }
    }

}
