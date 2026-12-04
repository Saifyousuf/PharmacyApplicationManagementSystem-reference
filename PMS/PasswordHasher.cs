using System;
using System.Security.Cryptography;

namespace PMS
{
    internal static class PasswordHasher
    {
        private const int Iterations = 120000;
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const string Prefix = "$pbkdf2-sha256$";

        public static string Hash(string password)
        {
            if (password == null) throw new ArgumentNullException("password");

            byte[] salt = new byte[SaltSize];
            using (RandomNumberGenerator random = RandomNumberGenerator.Create())
            {
                random.GetBytes(salt);
            }

            byte[] hash;
            using (Rfc2898DeriveBytes derive = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
            {
                hash = derive.GetBytes(HashSize);
            }

            return Prefix + Iterations + "$" + Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(hash);
        }

        public static bool IsHashed(string value)
        {
            return value != null && value.StartsWith(Prefix, StringComparison.Ordinal);
        }

        public static bool Verify(string password, string storedValue)
        {
            if (password == null || String.IsNullOrEmpty(storedValue)) return false;

            // Accept old plain-text rows temporarily so existing accounts can be upgraded at login.
            if (!IsHashed(storedValue))
            {
                return String.Equals(password, storedValue, StringComparison.Ordinal);
            }

            try
            {
                string[] parts = storedValue.Split('$');
                int iterations = Int32.Parse(parts[2]);
                if (iterations < 10000 || iterations > 1000000) return false;

                byte[] salt = Convert.FromBase64String(parts[3]);
                byte[] expected = Convert.FromBase64String(parts[4]);
                if (salt.Length < 16 || expected.Length != HashSize) return false;

                byte[] actual;
                using (Rfc2898DeriveBytes derive = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
                {
                    actual = derive.GetBytes(expected.Length);
                }

                int difference = 0;
                for (int i = 0; i < expected.Length; i++) difference |= expected[i] ^ actual[i];
                return difference == 0;
            }
            catch (FormatException) { return false; }
            catch (ArgumentException) { return false; }
            catch (IndexOutOfRangeException) { return false; }
            catch (OverflowException) { return false; }
        }
    }
}
