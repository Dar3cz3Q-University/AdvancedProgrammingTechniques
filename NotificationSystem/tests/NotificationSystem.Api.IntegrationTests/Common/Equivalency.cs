using FluentAssertions.Equivalency;

namespace NotificationSystem.Api.IntegrationTests.Common;

public static class Equivalency
{
    // PostgreSQL stores timestamps with microsecond precision, while .NET clocks tick every 100 ns,
    // so a notification returned straight after a change can differ slightly from the stored one.
    public static EquivalencyOptions<T> WithDatabasePrecision<T>(EquivalencyOptions<T> options) => options
        .Using<DateTimeOffset>(context => context.Subject.Should().BeCloseTo(context.Expectation, TimeSpan.FromMicroseconds(1)))
        .WhenTypeIs<DateTimeOffset>();
}
