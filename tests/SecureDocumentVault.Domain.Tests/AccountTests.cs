using SecureDocumentVault.Domain;

namespace SecureDocumentVault.Domain.Tests;

public class AccountTests
{
    [Fact]
    public void Register_keeps_the_email()
    {
        var email = Email.Create("amina@example.com");
        var password = Password.Create("correct horse battery staple");
        var hasher = new PasswordHasher();

        var account = Account.Register(email, password, hasher);
        Assert.Equal(email, account.Email);
    }
    [Fact]
    public void Register_stores_a_hash_that_verifies_the_password()
    {
       var email = Email.Create("amina@example.com");
        var password = Password.Create("correct horse battery staple");
        var hasher = new PasswordHasher();
        var account = Account.Register(email, password, hasher);
        Assert.True(hasher.Verify(password, account.PasswordHash));
    }
}

