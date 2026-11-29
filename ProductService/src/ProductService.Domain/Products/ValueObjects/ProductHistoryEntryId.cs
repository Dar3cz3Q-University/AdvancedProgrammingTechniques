using Shared.Domain.Models;

namespace ProductService.Domain.Products.ValueObjects;

public sealed class ProductHistoryEntryId : ValueObject
{
    private ProductHistoryEntryId(Guid value)
    {
        Value = value;
    }

    public Guid Value { get; private set; }

    public static ProductHistoryEntryId CreateUnique() => new(Guid.CreateVersion7());

    public static ProductHistoryEntryId Create(Guid value) => new(value);

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}
