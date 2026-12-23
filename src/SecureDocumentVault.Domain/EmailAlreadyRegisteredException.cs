namespace SecureDocumentVault.Domain;

public sealed class EmailAlreadyRegisteredException : Exception
{
    public EmailAlreadyRegisteredException(Email email)
        : base($"An account with email '{email.Value}' already exists.")
    {
    }
}