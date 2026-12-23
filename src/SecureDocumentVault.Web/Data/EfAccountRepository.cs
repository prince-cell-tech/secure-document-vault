using Microsoft.EntityFrameworkCore;

using SecureDocumentVault.Domain;

namespace SecureDocumentVault.Web.Data;

public sealed class EfAccountRepository : IAccountRepository
{
    private readonly VaultDbContext _db;

    public EfAccountRepository(VaultDbContext db)
    {
        _db = db;
    }

    public Task<bool> ExistsByEmailAsync(Email email, CancellationToken cancellationToken = default)
        => _db.Accounts.AnyAsync(a => a.Email == email.Value, cancellationToken);

    public async Task AddAsync(Account account, CancellationToken cancellationToken = default)
    {
        _db.Accounts.Add(new AccountRow
        {
            Id = Guid.NewGuid(),
            Email = account.Email.Value,
            PasswordHash = account.PasswordHash.Value,
        });

        await _db.SaveChangesAsync(cancellationToken);
    }
}