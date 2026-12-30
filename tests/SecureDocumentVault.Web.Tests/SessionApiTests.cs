using System.Net;
using System.Net.Http.Json;

using FluentAssertions;

using Microsoft.Extensions.DependencyInjection;

using SecureDocumentVault.Web.Data;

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
    [Fact]
    public async Task Delete_session_clears_the_cookie_and_revokes_the_session()
    {
        using var factory = new VaultApiFactory();
        var client = factory.CreateClient();
        await client.PostAsJsonAsync("/api/accounts", new
        {
            email = "amina@example.com",
            password = "correct horse battery staple"
        });
        var signIn = await client.PostAsJsonAsync("/api/sessions", new
        {
            email = "amina@example.com",
            password = "correct horse battery staple"
        });
        signIn.StatusCode.Should().Be(HttpStatusCode.NoContent);
        var response = await client.DeleteAsync("/api/sessions");
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        response.Headers.TryGetValues("Set-Cookie", out var setCookies).Should().BeTrue("signing out must clear the session cookie");
        var cookie = setCookies!.Should().ContainSingle().Subject;
        cookie.Should().StartWith("vault_session=;");
        cookie.Should().ContainEquivalentOf("expires=");

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<VaultDbContext>();
        db.Sessions.Should().BeEmpty("signing out must revoke the session on the server");
    }
}