using SecureDocumentVault.Domain;

namespace SecureDocumentVault.Domain.Tests;

public class EmailTests
{
    [Fact]
    public void Create_keeps_a_valid_email()
    {
        var email = Email.Create("amina@example.com");

        Assert.Equal("amina@example.com", email.Value);
    }
}