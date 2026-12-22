namespace SecureDocumentVault.Domain;

public sealed record Password
{
    private readonly string _value;

    private Password(string value)
    {
        _value = value;
    }

    public static Password Create(string value) => new(value);

    internal string Reveal() => _value;

    public override string ToString() => "Password(***)";
}