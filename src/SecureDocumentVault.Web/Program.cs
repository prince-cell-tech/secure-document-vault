using Microsoft.EntityFrameworkCore;

using SecureDocumentVault.Domain;
using SecureDocumentVault.Web.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<VaultDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Vault") ?? "Data Source=vault.db"));
builder.Services.AddScoped<IAccountRepository, EfAccountRepository>();
builder.Services.AddSingleton(new PasswordHasher(Argon2Parameters.Production));
builder.Services.AddScoped<AccountRegistration>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<VaultDbContext>();
    db.Database.EnsureCreated();
}

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapPost("/api/accounts", async (RegisterRequest request, AccountRegistration registration, CancellationToken ct) =>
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

app.Run();

public partial class Program { }

public sealed record RegisterRequest(string? Email, string? Password);