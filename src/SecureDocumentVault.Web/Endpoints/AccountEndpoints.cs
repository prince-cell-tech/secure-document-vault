using SecureDocumentVault.Domain;

namespace SecureDocumentVault.Web.Endpoints;

public static class AccountEndpoints
{
    public static void MapAccountEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/api/accounts", async (RegisterRequest request, AccountRegistration registration, CancellationToken ct) =>
        {
            Email email;
            Password password;
            try
            {
                email = Email.Create(request.Email ?? "");
                password = Password.Create(request.Password ?? "");
            }
            catch (ArgumentException)
            {
                return Results.BadRequest(new { error = "Invalid email or password." });
            }

            try
            {
                var account = await registration.RegisterAsync(email, password, ct);
                return Results.Created((string?)null, new { email = account.Email.Value });
            }
            catch (EmailAlreadyRegisteredException)
            {
                return Results.Conflict(new { error = "An account with this email already exists." });
            }
        });
    }
}

public sealed record RegisterRequest(string? Email, string? Password);
