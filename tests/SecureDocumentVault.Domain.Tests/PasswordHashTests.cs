using SecureDocumentVault.Domain;

namespace SecureDocumentVault.Domain.Tests;

public class PasswordHashTests
{
    [Fact]
    public void ToString_does_not_reveal_the_encoded_value()
    {
        var hash = new PasswordHasher().Hash(Password.Create("correct horse battery staple"));

        Assert.DoesNotContain(hash.Value, hash.ToString());
    }
}