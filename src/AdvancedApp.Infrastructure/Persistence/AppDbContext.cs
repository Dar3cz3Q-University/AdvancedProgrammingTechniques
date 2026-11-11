using AdvancedApp.Application.Common.Exceptions;
using AdvancedApp.Application.Common.Interfaces.Persistence;
using AdvancedApp.Domain.ForbiddenPhrases;
using AdvancedApp.Domain.Products;
using EntityFramework.Exceptions.Common;
using Microsoft.EntityFrameworkCore;

namespace AdvancedApp.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<Product> Products => Set<Product>();

    public DbSet<ProductHistoryEntry> ProductHistory => Set<ProductHistoryEntry>();

    public DbSet<ForbiddenPhrase> ForbiddenPhrases => Set<ForbiddenPhrase>();

    public override async Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }
        catch (UniqueConstraintException exception)
        {
            throw new UniqueConstraintViolationException("A unique constraint was violated.", exception);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("citext");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
