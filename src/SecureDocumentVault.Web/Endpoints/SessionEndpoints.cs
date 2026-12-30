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
        endpoints.MapDelete("/api/sessions", async (
            HttpContext context,
            AccountAuthentication authentication,
            IWebHostEnvironment environment,
            CancellationToken ct
            ) =>
        {
            var rawToken = context.Request.Cookies["vault_session"];
            if (!string.IsNullOrEmpty(rawToken))
            {
                await authentication.SignOutAsync(SessionToken.FromRevealed(rawToken), ct);
            }
            ;
            context.Response.Cookies.Delete(
                "vault_session",
                new CookieOptions
                {
                    HttpOnly = true,
                    SameSite = SameSiteMode.Lax,
                    Path = "/",
                    Secure = !environment.IsDevelopment()
                }
                );
            return Results.NoContent();
        });
    }
}

public sealed record SignInRequest(string? Email, string? Password);