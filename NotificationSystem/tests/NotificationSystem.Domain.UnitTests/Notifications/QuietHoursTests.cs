using System.Globalization;
using NotificationSystem.Domain.Notifications;
using NotificationSystem.Domain.Notifications.ValueObjects;

namespace NotificationSystem.Domain.UnitTests.Notifications;

public sealed class QuietHoursTests
{
    private static readonly TimeZoneInfo _warsaw = TimeZoneInfo.FindSystemTimeZoneById("Europe/Warsaw");

    // Quiet hours 22:00-08:00; Europe/Warsaw is UTC+1 in winter and UTC+2 in summer.
    [Theory]
    [InlineData("2030-01-15 12:00", "2030-01-15 11:00")] // daytime: unchanged
    [InlineData("2030-01-15 21:59", "2030-01-15 20:59")] // just before quiet hours: unchanged
    [InlineData("2030-01-15 22:00", "2030-01-16 07:00")] // start of quiet hours: next morning
    [InlineData("2030-01-15 23:30", "2030-01-16 07:00")] // before midnight: next morning
    [InlineData("2030-01-16 00:30", "2030-01-16 07:00")] // after midnight: the same morning
    [InlineData("2030-01-16 07:59", "2030-01-16 07:00")] // just before the end: the same morning
    [InlineData("2030-01-16 08:00", "2030-01-16 07:00")] // end of quiet hours: unchanged
    [InlineData("2030-03-30 23:00", "2030-03-31 06:00")] // clocks go forward overnight: 08:00 is already UTC+2
    [InlineData("2030-10-26 23:00", "2030-10-27 07:00")] // clocks go back overnight: 08:00 is already UTC+1
    public void NextAllowedMoment_DefaultQuietHours_ReturnsExpectedMoment(string warsawTime, string expectedUtc)
    {
        var moment = InWarsaw(warsawTime);

        var allowed = NotificationRules.QuietHours.NextAllowedMoment(moment, _warsaw);

        allowed.Should().Be(Utc(expectedUtc));
    }

    [Theory]
    [InlineData("2030-01-15 12:59", "2030-01-15 11:59")] // before: unchanged
    [InlineData("2030-01-15 13:00", "2030-01-15 14:00")] // start: moved to the end the same day
    [InlineData("2030-01-15 14:30", "2030-01-15 14:00")] // inside: moved to the end the same day
    [InlineData("2030-01-15 15:00", "2030-01-15 14:00")] // end: unchanged
    public void NextAllowedMoment_QuietHoursWithinOneDay_ReturnsExpectedMoment(string warsawTime, string expectedUtc)
    {
        var quietHours = new QuietHours(new TimeOnly(13, 0), new TimeOnly(15, 0));

        var allowed = quietHours.NextAllowedMoment(InWarsaw(warsawTime), _warsaw);

        allowed.Should().Be(Utc(expectedUtc));
    }

    [Fact]
    public void Constructor_SameStartAndEnd_Throws()
    {
        var create = () => new QuietHours(new TimeOnly(8, 0), new TimeOnly(8, 0));

        create.Should().Throw<ArgumentException>();
    }

    private static DateTimeOffset InWarsaw(string localTime)
    {
        var local = DateTime.Parse(localTime, CultureInfo.InvariantCulture);

        return new DateTimeOffset(local, _warsaw.GetUtcOffset(local));
    }

    private static DateTimeOffset Utc(string utcTime) =>
        new(DateTime.Parse(utcTime, CultureInfo.InvariantCulture), TimeSpan.Zero);
}
