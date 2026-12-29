using SecureDocumentVault.Domain;

namespace SecureDocumentVault.Web.Endpoints;

public static class SessionEndpoints
{
    public static void MapSessionEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/api/sessions", async (
            SignInRequest request,
            AccountAuthentication authentication,
            HttpContext context,
            IWebHostEnvironment environment,
            CancellationToken ct) =>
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
                return Results.Unauthorized();
            }

            try
            {
                var token = await authentication.SignInAsync(email, password, ct);
                context.Response.Cookies.Append(
                    "vault_session",
                    token.Reveal(),
                    new CookieOptions
                    {
                        HttpOnly = true,
                        SameSite = SameSiteMode.Lax,
                        Path = "/",
                        Secure = !environment.IsDevelopment(),
                    });

                return Results.NoContent();
            }
            catch (InvalidCredentialsException)
            {
                return Results.Unauthorized();
            }
        });
    }
}

public sealed record SignInRequest(string? Email, string? Password);