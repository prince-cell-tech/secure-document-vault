using System.Net;
using System.Net.Http.Json;

using FluentAssertions;

namespace SecureDocumentVault.Web.Tests;

public class SessionApiTests
{
    [Fact]
    public async Task Post_session_with_valid_credentials_returns_204_and_sets_the_session_cookie()
    {
        using var factory = new VaultApiFactory();
        var client = factory.CreateClient();
        await client.PostAsJsonAsync("/api/accounts", new
        {
            email = "amina@example.com",
            password = "correct horse battery staple",
        });

        var response = await client.PostAsJsonAsync("/api/sessions", new
        {
            email = "amina@example.com",
            password = "correct horse battery staple",
        });

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        response.Headers.TryGetValues("Set-Cookie", out var setCookies)
            .Should().BeTrue("sign-in must set the session cookie");
        var cookie = setCookies!.Should().ContainSingle().Subject;
        cookie.Should().StartWith("vault_session=");
        cookie.Should().ContainEquivalentOf("httponly",
            "the browser must not expose the session token to JavaScript");
        cookie.Should().ContainEquivalentOf("samesite=lax");
        cookie.Should().ContainEquivalentOf("path=/");
    }
}