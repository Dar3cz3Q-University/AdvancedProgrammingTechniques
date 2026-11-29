using Shared.Domain.Models;

namespace ShoppingCart.Domain.Carts.ValueObjects;

public sealed class CartId : ValueObject
{
    private CartId(Guid value)
    {
        Value = value;
    }

    public Guid Value { get; private set; }

    public static CartId CreateUnique() => new(Guid.CreateVersion7());

    public static CartId Create(Guid value) => new(value);

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}
