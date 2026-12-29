using Microsoft.EntityFrameworkCore;

using SecureDocumentVault.Domain;

namespace SecureDocumentVault.Web.Data;

public sealed class EfSessionRepository : ISessionRepository
{
    private readonly VaultDbContext _db;

    public EfSessionRepository(VaultDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(Session session, CancellationToken cancellationToken = default)
    {
        var row = new SessionRow
        {
            TokenHash = session.TokenHash,
            Email = session.Email.Value,
            ExpiresAt = session.ExpiresAt,
        };

        _db.Sessions.Add(row);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<Session?> FindByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default)
    {
        var row = await _db.Sessions.AsNoTracking()
            .FirstOrDefaultAsync(s => s.TokenHash == tokenHash, cancellationToken);

        return row is null
            ? null
            : new Session(Email.Create(row.Email), row.TokenHash, row.ExpiresAt);
    }

    public async Task RemoveByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default)
    {
        var row = await _db.Sessions.FindAsync([tokenHash], cancellationToken);
        if (row is null)
        {
            return;
        }

        _db.Sessions.Remove(row);
        await _db.SaveChangesAsync(cancellationToken);
    }

}