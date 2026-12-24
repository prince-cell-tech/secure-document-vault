namespace SecureDocumentVault.Domain;

public sealed record Account
{
    public Email Email { get; }
    public PasswordHash PasswordHash { get; }

    private Account(Email email, PasswordHash passwordHash)
    {
        Email = email;
        PasswordHash = passwordHash;
    }

    public static Account Register(Email email, Password password, PasswordHasher hasher)
    {
        return new(email, hasher.Hash(password));
    }
    internal static Account FromStored(Email email, PasswordHash passwordHash) => new(email, passwordHash);
}