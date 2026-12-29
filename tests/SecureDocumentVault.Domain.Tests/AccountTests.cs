using FluentAssertions;

using SecureDocumentVault.Domain;

namespace SecureDocumentVault.Domain.Tests;

public class AccountTests
{
    [Fact]
    public void Register_keeps_the_email()
    {
        var email = Email.Create("amina@example.com");
        var password = Password.Create("correct horse battery staple");
        var hasher = new PasswordHasher(Argon2Parameters.InsecureForTests);

        var account = Account.Register(email, password, hasher);

        account.Email.Should().Be(email);
    }

    [Fact]
    public void Register_stores_a_hash_that_verifies_the_password()
    {
        var email = Email.Create("amina@example.com");
        var password = Password.Create("correct horse battery staple");
        var hasher = new PasswordHasher(Argon2Parameters.InsecureForTests);

        var account = Account.Register(email, password, hasher);

        hasher.Verify(password, account.PasswordHash).Should().BeTrue(
            "Register must store a hash that verifies the original password");
    }
}