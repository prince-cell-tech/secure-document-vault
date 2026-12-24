namespace SecureDocumentVault.Domain;

public interface IAccountRepository
{
    Task<bool> ExistsByEmailAsync(Email email, CancellationToken cancellationToken = default);
    Task AddAsync(Account account, CancellationToken cancellationToken = default);
    Task<Account?> FindByEmailAsync(Email email, CancellationToken cancellationToken = default);
}
