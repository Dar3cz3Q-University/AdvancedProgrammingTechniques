using Shared.Domain.Models;

namespace NotificationSystem.Domain.Notifications.ValueObjects;

public sealed class QuietHours : ValueObject
{
    public QuietHours(TimeOnly start, TimeOnly end)
    {
        if (start == end)
        {
            throw new ArgumentException("Quiet hours must start and end at different times.", nameof(end));
        }

        Start = start;
        End = end;
    }

    public TimeOnly Start { get; }

    public TimeOnly End { get; }

    public bool Contains(TimeOnly time) => Start < End
        ? time >= Start && time < End
        : time >= Start || time < End;

    public DateTimeOffset NextAllowedMoment(DateTimeOffset moment, TimeZoneInfo timeZone)
    {
        var local = TimeZoneInfo.ConvertTime(moment, timeZone);
        var time = TimeOnly.FromDateTime(local.DateTime);

        if (!Contains(time))
        {
            return moment;
        }

        var date = DateOnly.FromDateTime(local.DateTime);
        var endsTomorrow = Start > End && time >= Start;
        var localEnd = (endsTomorrow ? date.AddDays(1) : date).ToDateTime(End);

        return new DateTimeOffset(localEnd, timeZone.GetUtcOffset(localEnd)).ToUniversalTime();
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Start;
        yield return End;
    }
}
