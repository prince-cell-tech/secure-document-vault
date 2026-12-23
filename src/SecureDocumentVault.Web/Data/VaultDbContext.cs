using Microsoft.EntityFrameworkCore;

namespace SecureDocumentVault.Web.Data;

public sealed class VaultDbContext(DbContextOptions<VaultDbContext> options) : DbContext(options)
{
    public DbSet<AccountRow> Accounts => Set<AccountRow>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AccountRow>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Email).IsRequired();
            entity.Property(a => a.PasswordHash).IsRequired();
            entity.HasIndex(a => a.Email).IsUnique();
        });
    }
}