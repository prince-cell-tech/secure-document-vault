using FluentAssertions;

using SecureDocumentVault.Domain;

namespace SecureDocumentVault.Domain.Tests;

public class PasswordHashTests
{
    [Fact]
    public void ToString_does_not_reveal_the_encoded_value()
    {
        var hash = new PasswordHasher(Argon2Parameters.InsecureForTests)
            .Hash(Password.Create("correct horse battery staple"));

        hash.ToString().Should().NotContain(hash.Value);
    }
}
