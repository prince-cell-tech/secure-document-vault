using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

using SecureDocumentVault.Domain;

namespace SecureDocumentVault.Web.Data;

public sealed class EfAccountRepository : IAccountRepository
{
    private const int SqliteConstraintUnique = 2067;

    private readonly VaultDbContext _db;

    public EfAccountRepository(VaultDbContext db)
    {
        _db = db;
    }

    public Task<bool> ExistsByEmailAsync(Email email, CancellationToken cancellationToken = default)
        => _db.Accounts.AnyAsync(a => a.Email == email.Value, cancellationToken);

    public async Task AddAsync(Account account, CancellationToken cancellationToken = default)
    {
        var row = new AccountRow
        {
            Id = Guid.NewGuid(),
            Email = account.Email.Value,
            PasswordHash = account.PasswordHash.Value,
        };

        _db.Accounts.Add(row);

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqliteException { SqliteExtendedErrorCode: SqliteConstraintUnique })
        {
            _db.Entry(row).State = EntityState.Detached;
            throw new EmailAlreadyRegisteredException(account.Email);
        }
    }
    public async Task<Account?> FindByEmailAsync(Email email, CancellationToken cancellationToken = default)
    {
        var row = await _db.Accounts.AsNoTracking().FirstOrDefaultAsync(a => a.Email == email.Value, cancellationToken);
        return row is null ? null : Account.FromStored(Email.Create(row.Email), PasswordHash.FromEncoded(row.PasswordHash));
    }
}