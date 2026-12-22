using SecureDocumentVault.Domain;

namespace SecureDocumentVault.Domain.Tests;

public class PasswordHasherTests
{
    [Fact]
    public void Verify_accepts_the_correct_password()
    {
        var hasher = new PasswordHasher();
        var hash = hasher.Hash("correct horse battery staple");

        Assert.True(hasher.Verify("correct horse battery staple", hash));
    }

    [Fact]
    public void Verify_rejects_a_wrong_password()
    {
        var hasher = new PasswordHasher();
        var hash = hasher.Hash("correct horse battery staple");

        Assert.False(hasher.Verify("correct horse battery stapl", hash));
    }
    [Fact]
    public void Hash_never_returns_the_plaintext()
    {
        var hasher = new PasswordHasher();
        const string password = "correct horse battery staple";

        var hash = hasher.Hash(password);
        Assert.DoesNotContain(password, hash);
    }
    [Fact]
    public void Hash_uses_a_unique_salt_each_time()
    {
        var hasher = new PasswordHasher();

        var first = hasher.Hash("correct horse battery staple");
        var second = hasher.Hash("correct horse battery staple");

        Assert.NotEqual(first, second);
    }
}