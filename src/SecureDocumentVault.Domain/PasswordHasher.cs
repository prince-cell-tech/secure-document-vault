using System.Security.Cryptography;
using System.Text;

using Konscious.Security.Cryptography;

namespace SecureDocumentVault.Domain;

public sealed class PasswordHasher
{
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int Iterations = 3;
    private const int MemorySize = 64 * 1024; // KiB → 64 MiB
    private const int Parallelism = 1;

    public PasswordHash Hash(Password password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Derive(password.Reveal(), salt);
        return PasswordHash.FromEncoded($"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}");
    }

    public bool Verify(Password password, PasswordHash stored)
    {
        var parts = stored.Value.Split('.');
        if (parts.Length != 2)
        {
            return false;
        }

        var salt = Convert.FromBase64String(parts[0]);
        var expected = Convert.FromBase64String(parts[1]);
        var actual = Derive(password.Reveal(), salt);

        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }

    private static byte[] Derive(string password, byte[] salt)
    {
        using var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
        {
            Salt = salt,
            DegreeOfParallelism = Parallelism,
            MemorySize = MemorySize,
            Iterations = Iterations,
        };

        return argon2.GetBytes(HashSize);
    }
}