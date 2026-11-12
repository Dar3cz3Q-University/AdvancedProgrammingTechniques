using System.Diagnostics.CodeAnalysis;
using System.Net.Mail;
using System.Text.RegularExpressions;
using NotificationSystem.Domain.Notifications.ValueObjects;

namespace NotificationSystem.Domain.Notifications;

public static partial class NotificationRules
{
    public const int MaxRecipientLength = 254;
    public const int MaxContentLength = 2000;
    public const int MaxDeliveryAttempts = 3;

    public static readonly QuietHours QuietHours = new(new TimeOnly(22, 0), new TimeOnly(8, 0));

    public static bool TryParseChannel(string channel, out NotificationChannel parsedChannel) =>
        TryParseName(channel, out parsedChannel);

    public static bool TryParsePriority(string priority, out NotificationPriority parsedPriority) =>
        TryParseName(priority, out parsedPriority);

    public static bool IsValidRecipient(NotificationChannel channel, string recipient) =>
        recipient.Length <= MaxRecipientLength && channel switch
        {
            NotificationChannel.Email => IsEmailAddress(recipient),
            NotificationChannel.Push => PushTopic().IsMatch(recipient),
            _ => false,
        };

    public static bool HasValidContent(string content) =>
        !string.IsNullOrWhiteSpace(content) && content.Length <= MaxContentLength;

    public static bool TryFindTimeZone(string timeZoneId, [NotNullWhen(true)] out TimeZoneInfo? timeZone)
    {
        timeZone = null;

        return !string.IsNullOrWhiteSpace(timeZoneId) && TimeZoneInfo.TryFindSystemTimeZoneById(timeZoneId, out timeZone);
    }

    public static bool IsLocalTime(DateTime time) => time.Kind == DateTimeKind.Unspecified;

    public static bool TryConvertToUtc(DateTime localTime, TimeZoneInfo timeZone, out DateTimeOffset utcTime)
    {
        utcTime = default;

        if (!IsLocalTime(localTime) || timeZone.IsInvalidTime(localTime))
        {
            return false;
        }

        // A time repeated by a clock change takes its first occurrence (the larger offset).
        var offset = timeZone.IsAmbiguousTime(localTime)
            ? timeZone.GetAmbiguousTimeOffsets(localTime).Max()
            : timeZone.GetUtcOffset(localTime);
        utcTime = new DateTimeOffset(localTime, offset).ToUniversalTime();

        return true;
    }

    private static bool TryParseName<TEnum>(string value, out TEnum parsed)
        where TEnum : struct, Enum
    {
        parsed = default;

        return Enum.GetNames<TEnum>().Contains(value, StringComparer.OrdinalIgnoreCase)
            && Enum.TryParse(value, ignoreCase: true, out parsed);
    }

    private static bool IsEmailAddress(string recipient) =>
        MailAddress.TryCreate(recipient, out var address) && address.Address == recipient;

    [GeneratedRegex("^[A-Za-z0-9_-]{1,64}$")]
    private static partial Regex PushTopic();
}
