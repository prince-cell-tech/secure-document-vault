namespace SecureDocumentVault.Domain;

public sealed record Email
{
    public string Value { get; }

    private Email(string value)
    {
        Value = value;
    }

    public static Email Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Any(char.IsWhiteSpace))
        {
            throw new ArgumentException("Email address is not valid.", nameof(value));
        }

        var at = value.IndexOf('@');
        if (at <= 0 || at != value.LastIndexOf('@') || at == value.Length - 1)
        {
            throw new ArgumentException("Email address is not valid.", nameof(value));
        }

        return new Email(value.ToLowerInvariant());
    }
}