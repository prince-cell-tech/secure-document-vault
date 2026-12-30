using FluentAssertions;

using SecureDocumentVault.Domain;

namespace SecureDocumentVault.Domain.Tests;

public class PasswordHasherTests
{
    private static PasswordHasher CreateHasher() => new(Argon2Parameters.InsecureForTests);

    [Fact]
    public void Default_hasher_uses_the_production_parameters()
    {
        new PasswordHasher().Parameters.Should().Be(Argon2Parameters.Production);
    }

    [Fact]
    public void Production_parameters_keep_the_documented_cost()
    {
        Argon2Parameters.Production.MemorySizeKiB.Should().Be(64 * 1024);
        Argon2Parameters.Production.Iterations.Should().Be(3);
        Argon2Parameters.Production.Parallelism.Should().Be(1);
    }

    [Fact]
    public void Verify_accepts_the_correct_password()
    {
        var hasher = CreateHasher();
        var password = Password.Create("correct horse battery staple");
        var hash = hasher.Hash(password);

        hasher.Verify(password, hash).Should().BeTrue(
            "a freshly hashed password must verify");
    }

    [Fact]
    public void Verify_rejects_a_wrong_password()
    {
        var hasher = CreateHasher();
        var hash = hasher.Hash(Password.Create("correct horse battery staple"));

        hasher.Verify(Password.Create("correct horse battery stapl"), hash).Should().BeFalse(
            "a wrong password must not verify");
    }

    [Fact]
    public void Hash_never_returns_the_plaintext()
    {
        var hasher = CreateHasher();
        var hash = hasher.Hash(Password.Create("correct horse battery staple"));

        hash.Value.Should().NotContain("correct horse battery staple");
    }

    [Fact]
    public void Hash_uses_a_unique_salt_each_time()
    {
        var hasher = CreateHasher();
        var password = Password.Create("correct horse battery staple");

        var first = hasher.Hash(password);
        var second = hasher.Hash(password);

        first.Should().NotBe(second);
    }
    [Fact]
    public void Verify_returns_false_for_a_malformed_stored_hash()
    {
        var hasher = CreateHasher();

        var verified = hasher.Verify(
            Password.Create("correct horse battery staple"),
            PasswordHash.FromEncoded("not-base64.not-base64"));

        verified.Should().BeFalse(
            "a malformed stored hash must fail verification instead of throwing");
    }
}
