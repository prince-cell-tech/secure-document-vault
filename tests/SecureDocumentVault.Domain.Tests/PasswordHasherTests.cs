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

        Assert.True(hasher.Verify(password, hash));
    }

    [Fact]
    public void Verify_rejects_a_wrong_password()
    {
        var hasher = new PasswordHasher();
        var hash = hasher.Hash(Password.Create("correct horse battery staple"));

        Assert.False(hasher.Verify(Password.Create("correct horse battery stapl"), hash));
    }

    [Fact]
    public void Hash_never_returns_the_plaintext()
    {
        var hasher = new PasswordHasher();
        var hash = hasher.Hash(Password.Create("correct horse battery staple"));

        Assert.DoesNotContain("correct horse battery staple", hash.Value);
    }

    [Fact]
    public void Hash_uses_a_unique_salt_each_time()
    {
        var hasher = new PasswordHasher();
        var password = Password.Create("correct horse battery staple");

        var first = hasher.Hash(password);
        var second = hasher.Hash(password);

        Assert.NotEqual(first, second);
    }
}