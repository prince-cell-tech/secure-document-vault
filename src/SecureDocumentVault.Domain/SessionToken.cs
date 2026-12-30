using System.Security.Cryptography;
using System.Text;

namespace SecureDocumentVault.Domain;

public sealed class SessionToken
{
    private readonly string _value;

    private SessionToken(string value)
    {
        _value = value;
    }

    public static SessionToken CreateRandom()
        => new(Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
            .Replace('+', '-')
            .Replace('/', '_')
            .TrimEnd('='));

    internal string Reveal() => _value;

    public string Hash()
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(_value))).ToLowerInvariant();

    public override string ToString() => "SessionToken(***)";
    internal static SessionToken FromRevealed(string value) => new(value);
}