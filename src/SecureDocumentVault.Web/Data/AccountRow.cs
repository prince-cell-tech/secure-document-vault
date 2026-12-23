namespace SecureDocumentVault.Web.Data;

public sealed class AccountRow
{
    public Guid Id { get; set; }
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
}