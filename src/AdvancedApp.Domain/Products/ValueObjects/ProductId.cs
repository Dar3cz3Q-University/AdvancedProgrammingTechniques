using AdvancedApp.Domain.Common.Models;

namespace AdvancedApp.Domain.Products.ValueObjects;

public sealed class ProductId : ValueObject
{
    private ProductId(Guid value)
    {
        Value = value;
    }

    public Guid Value { get; private set; }

    public static ProductId CreateUnique() => new(Guid.CreateVersion7());

    public static ProductId Create(Guid value) => new(value);

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}
