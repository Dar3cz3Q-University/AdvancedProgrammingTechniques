using EntityFramework.Exceptions.Common;
using Microsoft.EntityFrameworkCore;
using ProductService.Domain.ForbiddenPhrases;
using ProductService.Domain.Products;
using ProductService.Domain.Reservations;
using Shared.Application.Exceptions;
using Shared.Application.Persistence;

namespace ProductService.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<Product> Products => Set<Product>();

    public DbSet<ProductHistoryEntry> ProductHistory => Set<ProductHistoryEntry>();

    public DbSet<ForbiddenPhrase> ForbiddenPhrases => Set<ForbiddenPhrase>();

    public DbSet<Reservation> Reservations => Set<Reservation>();

    public override async Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new ConcurrencyConflictException("The record was changed by another operation.", exception);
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
