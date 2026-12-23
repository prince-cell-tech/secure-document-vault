using SecureDocumentVault.Domain;

namespace SecureDocumentVault.Domain.Tests;

public class AccountRegistrationTests
{
    [Fact]
    public async Task Register_stores_the_new_account()
    {
        var repository = new FakeAccountRepository();
        var registration = new AccountRegistration(repository, new PasswordHasher());
        var email = Email.Create("amina@example.com");
        var password = Password.Create("correct horse battery staple");

        var account = await registration.RegisterAsync(email, password);

        Assert.Contains(account, repository.Accounts);
    }
    [Fact]
    public async Task Register_rejects_a_duplicate_email()
    {
        var repository = new FakeAccountRepository();
        var registration = new AccountRegistration(repository, new PasswordHasher());
        var email = Email.Create("amina@example.com");

        await registration.RegisterAsync(email, Password.Create("correct horse battery staple"));

        await Assert.ThrowsAsync<EmailAlreadyRegisteredException>(
            () => registration.RegisterAsync(email, Password.Create("another horse battery staple")));

        Assert.Single(repository.Accounts);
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
    }
}