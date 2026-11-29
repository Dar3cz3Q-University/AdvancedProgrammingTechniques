using Shared.Domain.Models;

namespace ProductService.Domain.Reservations.ValueObjects;

public sealed class ReservationId : ValueObject
{
    private ReservationId(Guid value)
    {
        Value = value;
    }

    public Guid Value { get; private set; }

    public static ReservationId Create(Guid value) => new(value);

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}
