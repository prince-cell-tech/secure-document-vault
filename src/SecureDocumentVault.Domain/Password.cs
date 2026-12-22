namespace SecureDocumentVault.Domain;

public sealed record Password
{
    private readonly string _value;

    private Password(string value)
    {
        _value = value;
    }

    public static Password Create(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            throw new ArgumentException("Password cannot be empty.", nameof(value));
        }
        return new Password(value);
    }

    internal string Reveal() => _value;

    public override string ToString() => "Password(***)";
}