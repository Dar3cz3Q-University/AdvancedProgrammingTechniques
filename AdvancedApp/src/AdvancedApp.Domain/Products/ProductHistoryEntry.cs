using AdvancedApp.Domain.Common.Models;
using AdvancedApp.Domain.Products.ValueObjects;

namespace AdvancedApp.Domain.Products;

public sealed class ProductHistoryEntry : Entity<ProductHistoryEntryId>
{
    public ProductHistoryEntry(
        ProductId productId,
        ProductChangeType changeType,
        string propertyName,
        string? oldValue,
        string? newValue,
        DateTimeOffset changedAt)
        : base(ProductHistoryEntryId.CreateUnique())
    {
        ProductId = productId;
        ChangeType = changeType;
        PropertyName = propertyName;
        OldValue = oldValue;
        NewValue = newValue;
        ChangedAt = changedAt;
    }

    public ProductId ProductId { get; private set; }

    public ProductChangeType ChangeType { get; private set; }

    public string PropertyName { get; private set; }

    public string? OldValue { get; private set; }

    public string? NewValue { get; private set; }

    public DateTimeOffset ChangedAt { get; private set; }
}
