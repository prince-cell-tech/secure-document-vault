using System.Net;
using System.Net.Http.Json;
using FluentAssertions;

namespace SecureDocumentVault.Web.Tests;

public class AccountApiTests
{
    [Fact]
    public async Task Post_register_with_valid_input_returns_201()
    {
        using var factory = new VaultApiFactory();
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/accounts", new
        {
            email = "amina@example.com",
            password = "correct horse battery staple",
        });

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task Post_register_with_duplicate_email_returns_409()
    {
        using var factory = new VaultApiFactory();
        var client = factory.CreateClient();
        var payload = new
        {
            email = "amina@example.com",
            password = "correct horse battery staple",
        };

        var first = await client.PostAsJsonAsync("/api/accounts", payload);
        var second = await client.PostAsJsonAsync("/api/accounts", payload);

        first.StatusCode.Should().Be(HttpStatusCode.Created);
        second.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Theory]
    [InlineData("not-an-email", "correct horse battery staple")]
    [InlineData("amina@example.com", "")]
    public async Task Post_register_with_invalid_input_returns_400(string email, string password)
    {
        using var factory = new VaultApiFactory();
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/accounts", new { email, password });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Post_register_with_case_variant_duplicate_email_returns_409()
    {
        using var factory = new VaultApiFactory();
        var client = factory.CreateClient();

        var first = await client.PostAsJsonAsync("/api/accounts", new
        {
            email = "amina@example.com",
            password = "correct horse battery staple",
        });
        var second = await client.PostAsJsonAsync("/api/accounts", new
        {
            email = "Amina@Example.COM",
            password = "another horse battery staple",
        });

        first.StatusCode.Should().Be(HttpStatusCode.Created);
        second.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Post_register_response_contains_only_the_email()
    {
        using var factory = new VaultApiFactory();
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/accounts", new
        {
            email = "amina@example.com",
            password = "correct horse battery staple",
        });

        var body = await response.Content.ReadAsStringAsync();

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        body.Should().Be("{\"email\":\"amina@example.com\"}");
    }
}
