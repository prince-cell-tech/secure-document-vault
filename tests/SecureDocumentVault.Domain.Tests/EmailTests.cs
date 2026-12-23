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
    [Fact]
    public void Create_rejects_empty_email()
    {
        Assert.Throws<ArgumentException>(() => Email.Create(""));
    }
    [Fact]
    public void Create_rejects_whitespace_email()
    {
        Assert.Throws<ArgumentException>(() => Email.Create("   "));
    }
    [Fact]
    public void Create_rejects_email_without_at_sign()
    {
        Assert.Throws<ArgumentException>(() => Email.Create("amina.example.com"));
    }
    [Fact]
    public void Create_rejects_email_with_nothing_before_at()
    {
        Assert.Throws<ArgumentException>(() => Email.Create("@example.com"));
    }
    [Fact]
    public void Create_rejects_email_with_nothing_after_at()
    {
        Assert.Throws<ArgumentException>(() => Email.Create("amina@"));
    }
    [Fact]
    public void Create_rejects_email_with_multiple_at_signs()
    {
        Assert.Throws<ArgumentException>(() => Email.Create("amina@@example.com"));
    }
    [Fact]
    public void Create_rejects_email_with_whitespace_inside()
    {
        Assert.Throws<ArgumentException>(() => Email.Create("amina @example.com"));
    }
    [Fact]
    public void Create_normalizes_email_to_lowercase()
    {
        var email = Email.Create("Amina@Example.COM");

        Assert.Equal("amina@example.com", email.Value);
    }
}