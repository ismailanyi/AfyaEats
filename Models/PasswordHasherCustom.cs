using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using System;
using System.Security.Cryptography;

namespace AfyaEats.Models // **Correct Namespace: AfyaEats.Models**
{
    public static class PasswordHasherCustom
    {
        public static string HashPassword(string password, byte[] salt = null)
        {
            if (salt == null)
            {
                salt = new byte[128 / 8];
                using (var rngCsp = new RNGCryptoServiceProvider())
                {
                    rngCsp.GetBytes(salt);
                }
            }

            byte[] hashBytes = KeyDerivation.Pbkdf2(
                password: password,
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA512,
                iterationCount: 10000,
                numBytesRequested: 256 / 8);

            byte[] saltAndHash = new byte[salt.Length + hashBytes.Length];
            Buffer.BlockCopy(salt, 0, saltAndHash, 0, salt.Length);
            Buffer.BlockCopy(hashBytes, 0, saltAndHash, salt.Length, hashBytes.Length);
            return Convert.ToBase64String(saltAndHash);
        }

        public static bool VerifyPassword(string enteredPassword, string storedSaltAndHashBase64)
        {
            byte[] saltAndHashBytes = Convert.FromBase64String(storedSaltAndHashBase64);
            int saltLengthBytes = 128 / 8;

            byte[] saltBytes = new byte[saltLengthBytes];
            byte[] hashBytesStored = new byte[saltAndHashBytes.Length - saltLengthBytes];

            Buffer.BlockCopy(saltAndHashBytes, 0, saltBytes, 0, saltLengthBytes);
            Buffer.BlockCopy(saltAndHashBytes, saltLengthBytes, hashBytesStored, 0, hashBytesStored.Length);

            byte[] hashBytesEntered = KeyDerivation.Pbkdf2(
                password: enteredPassword,
                salt: saltBytes,
                prf: KeyDerivationPrf.HMACSHA512,
                iterationCount: 10000,
                numBytesRequested: hashBytesStored.Length);

            return CryptographicOperations.FixedTimeEquals(hashBytesStored, hashBytesEntered);
        }
    }
}