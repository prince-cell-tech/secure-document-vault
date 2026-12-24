using System.Security.Cryptography;
using System.Text;

using FluentAssertions;

using SecureDocumentVault.Domain;

namespace SecureDocumentVault.Domain.Tests;

public class SessionTokenTests
{
    [Fact]
    public void CreateRandom_produces_a_43_char_url_safe_token()
    {
        var token = SessionToken.CreateRandom();

        token.Reveal().Should().MatchRegex("^[A-Za-z0-9_-]{43}$");
    }

    [Fact]
    public void CreateRandom_produces_a_different_token_each_time()
    {
        var first = SessionToken.CreateRandom();
        var second = SessionToken.CreateRandom();

        first.Reveal().Should().NotBe(second.Reveal());
    }

    [Fact]
    public void Hash_is_the_sha256_of_the_revealed_token()
    {
        var token = SessionToken.CreateRandom();

        var expected = Convert.ToHexString(
            SHA256.HashData(Encoding.UTF8.GetBytes(token.Reveal()))).ToLowerInvariant();

        token.Hash().Should().Be(expected);
    }

    [Fact]
    public void ToString_masks_the_token()
    {
        var token = SessionToken.CreateRandom();

        token.ToString().Should().NotContain(token.Reveal());
    }
}