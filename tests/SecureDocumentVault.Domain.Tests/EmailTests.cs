using FluentAssertions;
using SecureDocumentVault.Domain;

namespace SecureDocumentVault.Domain.Tests;

public class EmailTests
{
    [Fact]
    public void Create_keeps_a_valid_email()
    {
        var email = Email.Create("amina@example.com");

        email.Value.Should().Be("amina@example.com");
    }

    [Fact]
    public void Create_rejects_empty_email()
    {
        Action act = () => Email.Create("");

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_rejects_whitespace_email()
    {
        Action act = () => Email.Create("   ");

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_rejects_email_without_at_sign()
    {
        Action act = () => Email.Create("amina.example.com");

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_rejects_email_with_nothing_before_at()
    {
        Action act = () => Email.Create("@example.com");

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_rejects_email_with_nothing_after_at()
    {
        Action act = () => Email.Create("amina@");

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_rejects_email_with_multiple_at_signs()
    {
        Action act = () => Email.Create("amina@@example.com");

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_rejects_email_with_whitespace_inside()
    {
        Action act = () => Email.Create("amina @example.com");

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_normalizes_email_to_lowercase()
    {
        var email = Email.Create("Amina@Example.COM");

        email.Value.Should().Be("amina@example.com");
    }
}
