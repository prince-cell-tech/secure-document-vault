using SecureDocumentVault.Domain;

namespace SecureDocumentVault.Domain.Tests;

public class PasswordTests
{
    [Fact]
    public void Create_rejects_empty_password()
    {
        Assert.Throws<ArgumentException>(() => Password.Create(""));
    }
    [Fact]
    public void ToString_masks_the_password()
    {
        var password = Password.Create("correct horse battery staple");

        Assert.Equal("Password(***)", password.ToString());
    }
}