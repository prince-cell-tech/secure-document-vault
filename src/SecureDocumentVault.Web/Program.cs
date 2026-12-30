using Microsoft.EntityFrameworkCore;

using SecureDocumentVault.Web;
using SecureDocumentVault.Web.Data;
using SecureDocumentVault.Web.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddVaultServices(builder.Configuration);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<VaultDbContext>();
    db.Database.Migrate();
}

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapAccountEndpoints();
app.MapSessionEndpoints();

app.Run();

public partial class Program { }
