using System.Net;
using System.Net.Http.Json;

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

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
}