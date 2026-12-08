using System;
using System.Security.Cryptography;

// Salted PBKDF2 (SHA-256) password hashing. Passwords are never stored in plain text.
public static class PasswordHasher
{
    const int CurrentIterations = 600000;
    const int LegacyIterations = 100000;
    const string Prefix = "pbkdf2-sha256$";

    public static string NewSalt()
    {
        byte[] b = new byte[16];
        using (RandomNumberGenerator r = RandomNumberGenerator.Create()) { r.GetBytes(b); }
        return Convert.ToBase64String(b);
    }

    public static string Hash(string password, string salt)
    {
        using (Rfc2898DeriveBytes d = new Rfc2898DeriveBytes(password, Convert.FromBase64String(salt), CurrentIterations, HashAlgorithmName.SHA256))
        {
            return Prefix + CurrentIterations.ToString(System.Globalization.CultureInfo.InvariantCulture) + "$" +
                Convert.ToBase64String(d.GetBytes(32));
        }
    }

    public static bool Verify(string password, string salt, string expectedHash)
    {
        try
        {
            int iterations = LegacyIterations;
            string encodedHash = expectedHash ?? "";
            if (encodedHash.StartsWith(Prefix, StringComparison.Ordinal))
            {
                string[] parts = encodedHash.Split('$');
                if (parts.Length != 3 || !int.TryParse(parts[1], out iterations) ||
                    iterations < LegacyIterations || iterations > CurrentIterations)
                    return false;
                encodedHash = parts[2];
            }

            byte[] expected = Convert.FromBase64String(encodedHash);
            if (expected.Length != 32) return false;
            byte[] actual;
            using (Rfc2898DeriveBytes d = new Rfc2898DeriveBytes(password ?? "", Convert.FromBase64String(salt), iterations, HashAlgorithmName.SHA256))
                actual = d.GetBytes(32);

            int difference = 0;
            for (int i = 0; i < actual.Length; i++) difference |= actual[i] ^ expected[i];
            return difference == 0;
        }
        catch (Exception) { return false; }
    }

    public static bool NeedsUpgrade(string storedHash)
    {
        if (string.IsNullOrWhiteSpace(storedHash) || !storedHash.StartsWith(Prefix, StringComparison.Ordinal)) return true;
        string[] parts = storedHash.Split('$');
        int iterations;
        return parts.Length != 3 || !int.TryParse(parts[1], out iterations) || iterations != CurrentIterations;
    }
}
