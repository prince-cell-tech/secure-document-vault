using FluentAssertions;


using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

using SecureDocumentVault.Domain;
using SecureDocumentVault.Web.Data;

namespace SecureDocumentVault.Web.Tests;

public class EfAccountRepositoryTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly VaultDbContext _db;
    private readonly EfAccountRepository _repository;

    public EfAccountRepositoryTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<VaultDbContext>()
            .UseSqlite(_connection)
            .Options;

        _db = new VaultDbContext(options);
        _db.Database.EnsureCreated();
        _repository = new EfAccountRepository(_db);
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public async Task AddAsync_saves_an_account_that_can_be_found_by_email()
    {
        var email = Email.Create("amina@example.com");
        var account = Account.Register(
            email,
            Password.Create("correct horse battery staple"),
            new PasswordHasher(Argon2Parameters.InsecureForTests));

        await _repository.AddAsync(account);

        (await _repository.ExistsByEmailAsync(email)).Should().BeTrue(
            "the account was just added and must be found by its email");
    }

    [Fact]
    public async Task AddAsync_rejects_a_duplicate_email()
    {
        var email = Email.Create("amina@example.com");
        var account = Account.Register(
            email,
            Password.Create("correct horse battery staple"),
            new PasswordHasher(Argon2Parameters.InsecureForTests));

        await _repository.AddAsync(account);

        Func<Task> act = () => _repository.AddAsync(account);

        await act.Should().ThrowAsync<EmailAlreadyRegisteredException>();
    }
    [Fact]
    public async Task FindByEmailAsync_returns_stored_account()
    {
        var email = Email.Create("amina@example.com");
        var account = Account.Register(email, Password.Create("correct horse battery staple"), new PasswordHasher(Argon2Parameters.InsecureForTests));
        await _repository.AddAsync(account);
        var found = await _repository.FindByEmailAsync(email);
        found.Should().NotBeNull();
        found.Email.Should().Be(account.Email);
        found.PasswordHash.Should().Be(account.PasswordHash);
    }
    [Fact]
    public async Task FindByEmailAsync_returns_null_for_an_unknown_email()
    {
        var found = await _repository.FindByEmailAsync(Email.Create("nobody@example.com"));
        found.Should().BeNull();
    }
}