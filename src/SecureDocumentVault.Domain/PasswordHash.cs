namespace SecureDocumentVault.Domain;

public sealed record PasswordHash
{
    public string Value { get; }

    private PasswordHash(string value)
    {
        Value = value;
    }

    internal static PasswordHash FromEncoded(string value) => new(value);

    public override string ToString() => "PasswordHash(***)";
}