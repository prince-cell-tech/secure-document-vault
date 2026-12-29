using Microsoft.EntityFrameworkCore;

using SecureDocumentVault.Domain;
using SecureDocumentVault.Web.Data;

namespace SecureDocumentVault.Web;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddVaultServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<VaultDbContext>(options =>
            options.UseSqlite(configuration.GetConnectionString("Vault") ?? "Data Source=vault.db"));
        services.AddScoped<IAccountRepository, EfAccountRepository>();
        services.AddSingleton(new PasswordHasher(Argon2Parameters.Production));
        services.AddScoped<AccountRegistration>();
        services.AddScoped<ISessionRepository, EfSessionRepository>();
        services.AddSingleton<TimeProvider>(TimeProvider.System);
        services.AddScoped<AccountAuthentication>();

        return services;
    }
}