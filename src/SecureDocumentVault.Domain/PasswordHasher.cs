using System.Security.Cryptography;
using System.Text;

using Konscious.Security.Cryptography;

namespace SecureDocumentVault.Domain;

public sealed class PasswordHasher
{
    private const int SaltSize = 16;
    private const int HashSize = 32;

    private readonly Argon2Parameters _parameters;

    public PasswordHasher() : this(Argon2Parameters.Production)
    {
    }

    public PasswordHasher(Argon2Parameters parameters)
    {
        _parameters = parameters;
    }

    public Argon2Parameters Parameters => _parameters;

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

        byte[] salt;
        byte[] expected;
        try
        {
            salt = Convert.FromBase64String(parts[0]);
            expected = Convert.FromBase64String(parts[1]);
        }
        catch (FormatException)
        {
            return false;
        }

        var actual = Derive(password.Reveal(), salt);

        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
    private byte[] Derive(string password, byte[] salt)
    {
        using var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
        {
            Salt = salt,
            DegreeOfParallelism = _parameters.Parallelism,
            MemorySize = _parameters.MemorySizeKiB,
            Iterations = _parameters.Iterations,
        };

        return argon2.GetBytes(HashSize);
    }
}
