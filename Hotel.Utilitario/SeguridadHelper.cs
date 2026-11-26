using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace Hotel.Utilitario
{
    public static class SeguridadHelper
    {
        private const string LegacySalt = "HOTEL_SALT_2026";
        private const string Pbkdf2Prefix = "PBKDF2";
        private const int Iterations = 100_000;
        private const int MaxSupportedIterations = 5_000_000;
        private const int SaltSize = 16;
        private const int KeySize = 32;

        public static string HashPassword(string password)
        {
            ArgumentNullException.ThrowIfNull(password);

            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                KeySize);

            return $"{Pbkdf2Prefix}${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
        }

        public static bool VerifyPassword(string password, string storedHash, out bool needsRehash)
        {
            needsRehash = false;

            if (string.IsNullOrEmpty(password) || string.IsNullOrWhiteSpace(storedHash))
                return false;

            string normalized = storedHash.Trim();

            if (normalized.StartsWith($"{Pbkdf2Prefix}$", StringComparison.Ordinal))
            {
                string[] parts = normalized.Split('$');
                if (parts.Length != 4)
                    return false;

                if (!int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out int iterations) ||
                    iterations <= 0 ||
                    iterations > MaxSupportedIterations)
                {
                    return false;
                }

                byte[] salt;
                byte[] expectedHash;
                try
                {
                    salt = Convert.FromBase64String(parts[2]);
                    expectedHash = Convert.FromBase64String(parts[3]);
                }
                catch (FormatException)
                {
                    return false;
                }

                if (salt.Length == 0 || expectedHash.Length == 0)
                    return false;

                byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(
                    password,
                    salt,
                    iterations,
                    HashAlgorithmName.SHA256,
                    expectedHash.Length);

                if (!CryptographicOperations.FixedTimeEquals(actualHash, expectedHash))
                    return false;

                needsRehash = iterations < Iterations;
                return true;
            }

            if (normalized.Length == 64)
            {
                byte[] expectedLegacyHash;
                try
                {
                    expectedLegacyHash = Convert.FromHexString(normalized);
                }
                catch (FormatException)
                {
                    return false;
                }

                byte[] legacyBytes = Encoding.UTF8.GetBytes($"{LegacySalt}:{password}");
                byte[] actualLegacyHash = SHA256.HashData(legacyBytes);

                if (!CryptographicOperations.FixedTimeEquals(actualLegacyHash, expectedLegacyHash))
                    return false;

                needsRehash = true;
                return true;
            }

            return false;
        }
    }
}
