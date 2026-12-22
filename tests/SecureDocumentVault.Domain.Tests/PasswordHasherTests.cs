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
}