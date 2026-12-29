using FluentAssertions;

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

using SecureDocumentVault.Domain;
using SecureDocumentVault.Web.Data;

namespace SecureDocumentVault.Web.Tests;

public class EfSessionRepositoryTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly VaultDbContext _db;
    private readonly EfSessionRepository _repository;

    public EfSessionRepositoryTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<VaultDbContext>()
            .UseSqlite(_connection)
            .Options;

        _db = new VaultDbContext(options);
        _db.Database.EnsureCreated();
        _repository = new EfSessionRepository(_db);
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public async Task AddAsync_saves_a_session_that_can_be_found_by_token_hash()
    {
        var session = new Session(
            Email.Create("amina@example.com"),
            SessionToken.CreateRandom().Hash(),
            new DateTimeOffset(2026, 12, 29, 12, 0, 0, TimeSpan.Zero));

        await _repository.AddAsync(session);

        var found = await _repository.FindByTokenHashAsync(session.TokenHash);

        found.Should().Be(session);
    }
    [Fact]
    public async Task RemoveByTokenHashAsync_deletes_the_session()
    {
        var session = new Session(
            Email.Create("amina@example.com"),
            SessionToken.CreateRandom().Hash(),
            new DateTimeOffset(2026, 12, 29, 12, 0, 0, TimeSpan.Zero));
        await _repository.AddAsync(session);

        await _repository.RemoveByTokenHashAsync(session.TokenHash);

        var found = await _repository.FindByTokenHashAsync(session.TokenHash);
        found.Should().BeNull("signing out must delete the stored session");
    }
}