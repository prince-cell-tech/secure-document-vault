namespace SecureDocumentVault.Domain;

public sealed class AccountAuthentication
{
    public static readonly TimeSpan SessionLifetime = TimeSpan.FromHours(12);

    private readonly IAccountRepository _accounts;
    private readonly ISessionRepository _sessions;
    private readonly PasswordHasher _hasher;
    private readonly TimeProvider _time;

    public AccountAuthentication(
        IAccountRepository accounts,
        ISessionRepository sessions,
        PasswordHasher hasher,
        TimeProvider? time = null)
    {
        _accounts = accounts;
        _sessions = sessions;
        _hasher = hasher;
        _time = time ?? TimeProvider.System;
    }

    public async Task<SessionToken> SignInAsync(
        Email email,
        Password password,
        CancellationToken cancellationToken = default)
    {
        var account = await _accounts.FindByEmailAsync(email, cancellationToken);

        if (account is null || !_hasher.Verify(password, account.PasswordHash))
        {
            throw new InvalidCredentialsException();
        }

        var token = SessionToken.CreateRandom();
        var session = new Session(
            account.Email,
            token.Hash(),
            _time.GetUtcNow().Add(SessionLifetime));

        await _sessions.AddAsync(session, cancellationToken);

        return token;
    }
    public async Task SignOutAsync(SessionToken token, CancellationToken cancellationToken = default)
    {
        await _sessions.RemoveByTokenHashAsync(token.Hash(), cancellationToken);
    }
    public async Task<Email?> AuthenticateAsync(
            SessionToken token,
            CancellationToken cancellationToken = default)
    {
        var session = await _sessions.FindByTokenHashAsync(token.Hash(), cancellationToken);

        if (session is null || session.ExpiresAt <= _time.GetUtcNow())
        {
            return null;
        }

        return session.Email;
    }
}