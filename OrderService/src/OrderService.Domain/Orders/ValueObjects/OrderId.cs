using Shared.Domain.Models;

namespace OrderService.Domain.Orders.ValueObjects;

public sealed class OrderId : ValueObject
{
    private OrderId(Guid value)
    {
        Value = value;
    }

    public Guid Value { get; private set; }

    public static OrderId CreateUnique() => new(Guid.CreateVersion7());

    public static OrderId Create(Guid value) => new(value);

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}
