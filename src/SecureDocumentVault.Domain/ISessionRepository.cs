namespace SecureDocumentVault.Domain;

public interface ISessionRepository
{
    Task AddAsync(Session session, CancellationToken cancellationToken = default);
    Task<Session?> FindByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default);
}