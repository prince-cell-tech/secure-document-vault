using FluentAssertions;
using SecureDocumentVault.Domain;

namespace SecureDocumentVault.Domain.Tests;

public class PasswordTests
{
    [Fact]
    public void Create_rejects_empty_password()
    {
        Action act = () => Password.Create("");

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void ToString_masks_the_password()
    {
        var password = Password.Create("correct horse battery staple");

        password.ToString().Should().Be("Password(***)");
    }
}
