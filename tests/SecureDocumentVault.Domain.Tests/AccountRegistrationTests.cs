using FluentAssertions;

using SecureDocumentVault.Domain;

namespace SecureDocumentVault.Domain.Tests;

public class AccountRegistrationTests
{
    [Fact]
    public async Task Register_stores_the_new_account()
    {
        var repository = new FakeAccountRepository();
        var registration = new AccountRegistration(repository, new PasswordHasher(Argon2Parameters.InsecureForTests));
        var email = Email.Create("amina@example.com");
        var password = Password.Create("correct horse battery staple");

        var account = await registration.RegisterAsync(email, password);

        repository.Accounts.Should().Contain(account);
    }

    [Fact]
    public async Task Register_rejects_a_duplicate_email()
    {
        var repository = new FakeAccountRepository();
        var registration = new AccountRegistration(repository, new PasswordHasher(Argon2Parameters.InsecureForTests));
        var email = Email.Create("amina@example.com");

        await registration.RegisterAsync(email, Password.Create("correct horse battery staple"));

        Func<Task> act = () => registration.RegisterAsync(
            email,
            Password.Create("another horse battery staple"));

        await act.Should().ThrowAsync<EmailAlreadyRegisteredException>();
        repository.Accounts.Should().ContainSingle();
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
        public Task<Account?> FindByEmailAsync(Email email, CancellationToken cancellationToken = default) => Task.FromResult(Accounts.FirstOrDefault(a => a.Email == email));
    }
}