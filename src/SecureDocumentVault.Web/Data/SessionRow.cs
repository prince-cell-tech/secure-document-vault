namespace SecureDocumentVault.Web.Data;

public sealed class SessionRow
{
    public string TokenHash { get; set; } = "";
    public string Email { get; set; } = "";
    public DateTimeOffset ExpiresAt { get; set; }
}
