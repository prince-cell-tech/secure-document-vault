using FluentAssertions;

using SecureDocumentVault.Domain;

namespace SecureDocumentVault.Domain.Tests;

public class AccountAuthenticationTests
{
    private readonly FakeAccountRepository _accounts = new();
    private readonly FakeSessionRepository _sessions = new();
    private readonly PasswordHasher _hasher = new(Argon2Parameters.InsecureForTests);
    private readonly DateTimeOffset _now = new(2026, 12, 24, 9, 0, 0, TimeSpan.Zero);
    private readonly AccountAuthentication _authentication;

    public AccountAuthenticationTests()
    {
        _authentication = new AccountAuthentication(
            _accounts, _sessions, _hasher, new FixedTimeProvider(_now));
    }

    [Fact]
    public async Task SignIn_with_valid_credentials_creates_a_session_with_the_hashed_token()
    {
        var email = Email.Create("amina@example.com");
        var password = Password.Create("correct horse battery staple");
        await _accounts.AddAsync(Account.Register(email, password, _hasher));

        var token = await _authentication.SignInAsync(email, password);

        _sessions.Sessions.Should().ContainSingle();
        var session = _sessions.Sessions[0];
        session.Email.Should().Be(email);
        session.TokenHash.Should().Be(token.Hash());
        session.ExpiresAt.Should().Be(_now.Add(AccountAuthentication.SessionLifetime));
    }

    [Fact]
    public async Task SignIn_with_wrong_password_throws_and_creates_no_session()
    {
        var email = Email.Create("amina@example.com");
        await _accounts.AddAsync(Account.Register(
            email, Password.Create("correct horse battery staple"), _hasher));

        Func<Task> act = () => _authentication.SignInAsync(
            email, Password.Create("wrong horse battery staple"));

        await act.Should().ThrowAsync<InvalidCredentialsException>();
        _sessions.Sessions.Should().BeEmpty();
    }

    [Fact]
    public async Task SignIn_with_unknown_email_throws_and_creates_no_session()
    {
        Func<Task> act = () => _authentication.SignInAsync(
            Email.Create("nobody@example.com"),
            Password.Create("correct horse battery staple"));

        await act.Should().ThrowAsync<InvalidCredentialsException>();
        _sessions.Sessions.Should().BeEmpty();
    }
    [Fact]
    public async Task Authenticate_with_a_valid_token_returns_the_account_email()
    {
        var email = Email.Create("amina@example.com");
        var password = Password.Create("correct horse battery staple");
        await _accounts.AddAsync(Account.Register(email, password, _hasher));
        var token = await _authentication.SignInAsync(email, password);

        var authenticated = await _authentication.AuthenticateAsync(token);

        authenticated.Should().Be(email);
    }

    [Fact]
    public async Task Authenticate_with_an_expired_token_returns_null()
    {
        var email = Email.Create("amina@example.com");
        var password = Password.Create("correct horse battery staple");
        await _accounts.AddAsync(Account.Register(email, password, _hasher));
        var token = await _authentication.SignInAsync(email, password);
        var atExpiry = new AccountAuthentication(
            _accounts, _sessions, _hasher,
            new FixedTimeProvider(_now.Add(AccountAuthentication.SessionLifetime)));

        var authenticated = await atExpiry.AuthenticateAsync(token);

        authenticated.Should().BeNull();
    }
    [Fact]
    public async Task SignOut_revokes_the_session_so_the_token_no_longer_authenticates()
    {
        var email = Email.Create("amina@example.com");
        var password = Password.Create("correct horse battery staple");
        await _accounts.AddAsync(Account.Register(email, password, _hasher));
        var token = await _authentication.SignInAsync(email, password);
        await _authentication.SignOutAsync(token);
        var authenticated = await _authentication.AuthenticateAsync(token);
        authenticated.Should().BeNull("signing out must revoke the session on the server");
    }


    private sealed class FakeAccountRepository : IAccountRepository
    {
        public List<Account> Accounts { get; } = [];

        public Task<bool> ExistsByEmailAsync(Email email, CancellationToken cancellationToken = default)
            => Task.FromResult(Accounts.Any(a => a.Email == email));

        public Task AddAsync(Account account, CancellationToken cancellationToken = default)
        {
            Accounts.Add(account);
            return Task.CompletedTask;
        }

        public Task<Account?> FindByEmailAsync(Email email, CancellationToken cancellationToken = default)
            => Task.FromResult(Accounts.FirstOrDefault(a => a.Email == email));
    }

    private sealed class FakeSessionRepository : ISessionRepository
    {
        public List<Session> Sessions { get; } = [];

        public Task AddAsync(Session session, CancellationToken cancellationToken = default)
        {
            Sessions.Add(session);
            return Task.CompletedTask;
        }

        public Task<Session?> FindByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(Sessions.FirstOrDefault(s => s.TokenHash == tokenHash));
        }

        public Task RemoveByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default)
        {
            Sessions.RemoveAll(s => s.TokenHash == tokenHash);
            return Task.CompletedTask;
        }
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}