using AdvancedApp.Application.Common.Interfaces.Persistence;
using AdvancedApp.Domain.ForbiddenPhrases;
using AdvancedApp.Domain.Products;
using Microsoft.EntityFrameworkCore;

namespace AdvancedApp.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<Product> Products => Set<Product>();

    public DbSet<ProductHistoryEntry> ProductHistory => Set<ProductHistoryEntry>();

    public DbSet<ForbiddenPhrase> ForbiddenPhrases => Set<ForbiddenPhrase>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("citext");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
