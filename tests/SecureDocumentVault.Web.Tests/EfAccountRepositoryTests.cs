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

        (await _repository.ExistsByEmailAsync(email)).Should().BeTrue();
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
}
