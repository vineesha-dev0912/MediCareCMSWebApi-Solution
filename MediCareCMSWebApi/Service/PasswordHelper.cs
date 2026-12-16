using System.Security.Cryptography;

namespace MediCareCMSWebApi.Service
{
    /// <summary>PBKDF2 password hashing. Stored form: v1.iterations.salt.hash (base64).</summary>
    public static class PasswordHelper
    {
        private const int Iterations = 100_000;
        private const string Prefix = "v1.";

        public static string Hash(string password)
        {
            var salt = RandomNumberGenerator.GetBytes(16);
            var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);
            return $"{Prefix}{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
        }

        public static bool IsHashed(string? stored) => stored != null && stored.StartsWith(Prefix);

        /// <summary>Verifies against a hash, or (legacy rows not yet upgraded) against plain text.</summary>
        public static bool Verify(string password, string? stored)
        {
            if (string.IsNullOrEmpty(stored)) return false;

            if (!IsHashed(stored))
                return CryptographicOperations.FixedTimeEquals(
                    System.Text.Encoding.UTF8.GetBytes(password),
                    System.Text.Encoding.UTF8.GetBytes(stored));

            var parts = stored.Split('.');
            if (parts.Length != 4 || !int.TryParse(parts[1], out var iterations)) return false;
            try
            {
                var salt = Convert.FromBase64String(parts[2]);
                var expected = Convert.FromBase64String(parts[3]);
                var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);
                return CryptographicOperations.FixedTimeEquals(actual, expected);
            }
            catch (FormatException) { return false; }
        }
    }
}
