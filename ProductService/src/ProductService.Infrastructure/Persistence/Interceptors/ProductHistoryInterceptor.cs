using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using ProductService.Domain.Products;

namespace ProductService.Infrastructure.Persistence.Interceptors;

public sealed class ProductHistoryInterceptor : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        RecordChanges(eventData.Context);

        return result;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        RecordChanges(eventData.Context);

        return ValueTask.FromResult(result);
    }

    private static void RecordChanges(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        context.ChangeTracker.DetectChanges();

        var changedAt = DateTimeOffset.UtcNow;
        var history = context.ChangeTracker.Entries<Product>()
            .SelectMany(entry => CreateEntries(entry, changedAt))
            .ToList();

        context.Set<ProductHistoryEntry>().AddRange(history);
    }

    private static IEnumerable<ProductHistoryEntry> CreateEntries(EntityEntry<Product> entry, DateTimeOffset changedAt)
    {
        var properties = entry.Properties.Where(property =>
            !property.Metadata.IsPrimaryKey() && !property.Metadata.IsConcurrencyToken);

        return entry.State switch
        {
            EntityState.Added => properties.Select(property => new ProductHistoryEntry(
                entry.Entity.Id,
                ProductChangeType.Created,
                property.Metadata.Name,
                oldValue: null,
                Format(property, property.CurrentValue),
                changedAt)),
            EntityState.Modified => properties.Where(property => property.IsModified).Select(property => new ProductHistoryEntry(
                entry.Entity.Id,
                ProductChangeType.Updated,
                property.Metadata.Name,
                Format(property, property.OriginalValue),
                Format(property, property.CurrentValue),
                changedAt)),
            EntityState.Deleted => properties.Select(property => new ProductHistoryEntry(
                entry.Entity.Id,
                ProductChangeType.Deleted,
                property.Metadata.Name,
                Format(property, property.OriginalValue),
                newValue: null,
                changedAt)),
            _ => [],
        };
    }

    private static string? Format(PropertyEntry property, object? value) => value switch
    {
        decimal number when property.Metadata.GetScale() is { } scale =>
            number.ToString($"F{scale}", CultureInfo.InvariantCulture),
        _ => Convert.ToString(value, CultureInfo.InvariantCulture),
    };
}
