namespace SecureDocumentVault.Domain;

public sealed record Session(Email Email, string TokenHash, DateTimeOffset ExpiresAt);
