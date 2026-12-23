using FluentAssertions;
using SecureDocumentVault.Domain;

namespace SecureDocumentVault.Domain.Tests;

public class PasswordHasherTests
{
    [Fact]
    public void Verify_accepts_the_correct_password()
    {
        var hasher = new PasswordHasher();
        var password = Password.Create("correct horse battery staple");
        var hash = hasher.Hash(password);

        hasher.Verify(password, hash).Should().BeTrue();
    }

    [Fact]
    public void Verify_rejects_a_wrong_password()
    {
        var hasher = new PasswordHasher();
        var hash = hasher.Hash(Password.Create("correct horse battery staple"));

        hasher.Verify(Password.Create("correct horse battery stapl"), hash).Should().BeFalse();
    }

    [Fact]
    public void Hash_never_returns_the_plaintext()
    {
        var hasher = new PasswordHasher();
        var hash = hasher.Hash(Password.Create("correct horse battery staple"));

        hash.Value.Should().NotContain("correct horse battery staple");
    }

    [Fact]
    public void Hash_uses_a_unique_salt_each_time()
    {
        var hasher = new PasswordHasher();
        var password = Password.Create("correct horse battery staple");

        var first = hasher.Hash(password);
        var second = hasher.Hash(password);

        first.Should().NotBe(second);
    }
}
