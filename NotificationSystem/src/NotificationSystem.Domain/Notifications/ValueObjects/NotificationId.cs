using Shared.Domain.Models;

namespace NotificationSystem.Domain.Notifications.ValueObjects;

public sealed class NotificationId : ValueObject
{
    private NotificationId(Guid value)
    {
        Value = value;
    }

    public Guid Value { get; private set; }

    public static NotificationId CreateUnique() => new(Guid.CreateVersion7());

    public static NotificationId Create(Guid value) => new(value);

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}
