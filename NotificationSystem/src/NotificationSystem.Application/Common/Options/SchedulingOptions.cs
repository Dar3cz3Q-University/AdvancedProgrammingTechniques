namespace NotificationSystem.Application.Common.Options;

public sealed class SchedulingOptions
{
    public const string SectionName = "Scheduling";

    public string MissedDispatchCron { get; init; } = string.Empty;

    public TimeSpan MissedDispatchGracePeriod { get; init; }
}
