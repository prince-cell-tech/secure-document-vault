using Microsoft.EntityFrameworkCore;

using SecureDocumentVault.Domain;
using SecureDocumentVault.Web.Data;
using SecureDocumentVault.Web.Endpoints;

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

app.MapAccountEndpoints();

app.Run();

public partial class Program { }