// File: Models/PasswordHasherCustom.cs
// Purpose: Updated to be more robust and use modern cryptographic classes.
// No longer needs an external salt, it will handle it internally.

using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using System;
using System.Security.Cryptography;

namespace AfyaEats.Models
{
    public static class PasswordHasherCustom
    {
        public static string HashPassword(string password)
        {
            // Generate a 128-bit salt using a secure PRNG
            byte[] salt = new byte[128 / 8];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            // Derive a 256-bit subkey (use HMACSHA512 with 10,000 iterations)
            byte[] hashBytes = KeyDerivation.Pbkdf2(
                password: password,
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA512,
                iterationCount: 10000,
                numBytesRequested: 256 / 8);

            // Combine salt and hash
            byte[] saltAndHash = new byte[salt.Length + hashBytes.Length];
            Buffer.BlockCopy(salt, 0, saltAndHash, 0, salt.Length);
            Buffer.BlockCopy(hashBytes, 0, saltAndHash, salt.Length, hashBytes.Length);

            // Return the combined salt and hash as a base64-encoded string
            return Convert.ToBase64String(saltAndHash);
        }

        public static bool VerifyPassword(string enteredPassword, string storedSaltAndHashBase64)
        {
            try
            {
                byte[] saltAndHashBytes = Convert.FromBase64String(storedSaltAndHashBase64);
                int saltLengthBytes = 128 / 8; // 16 bytes

                // Ensure the stored hash is long enough
                if (saltAndHashBytes.Length < saltLengthBytes)
                {
                    return false;
                }

                // Extract the salt from the start of the stored hash
                byte[] saltBytes = new byte[saltLengthBytes];
                Buffer.BlockCopy(saltAndHashBytes, 0, saltBytes, 0, saltLengthBytes);

                // Extract the stored hash (the part after the salt)
                byte[] hashBytesStored = new byte[saltAndHashBytes.Length - saltLengthBytes];
                Buffer.BlockCopy(saltAndHashBytes, saltLengthBytes, hashBytesStored, 0, hashBytesStored.Length);

                // Hash the entered password using the extracted salt
                byte[] hashBytesEntered = KeyDerivation.Pbkdf2(
                    password: enteredPassword,
                    salt: saltBytes,
                    prf: KeyDerivationPrf.HMACSHA512,
                    iterationCount: 10000,
                    numBytesRequested: hashBytesStored.Length);

                // Compare the two hashes in a way that resists timing attacks
                return CryptographicOperations.FixedTimeEquals(hashBytesStored, hashBytesEntered);
            }
            catch (FormatException)
            {
                // Handle cases where the stored hash is not a valid base64 string
                return false;
            }
        }
    }
}