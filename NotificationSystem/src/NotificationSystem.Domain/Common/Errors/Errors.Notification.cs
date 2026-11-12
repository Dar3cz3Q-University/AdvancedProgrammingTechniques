using System.Globalization;
using ErrorOr;
using NotificationSystem.Domain.Notifications;

namespace NotificationSystem.Domain.Common.Errors;

public static partial class Errors
{
    public static class Notification
    {
        public static Error NotFound => Error.NotFound(
            code: "Notification.NotFound",
            description: "Notification was not found.");

        public static Error UnknownChannel => Error.Validation(
            code: "Channel",
            description: $"Channel must be one of: {string.Join(", ", Enum.GetNames<NotificationChannel>())}.");

        public static Error UnknownPriority => Error.Validation(
            code: "Priority",
            description: $"Priority must be one of: {string.Join(", ", Enum.GetNames<NotificationPriority>())}.");

        public static Error InvalidContent => Error.Validation(
            code: "Content",
            description: string.Create(
                CultureInfo.InvariantCulture,
                $"Content must not be empty and can have at most {NotificationRules.MaxContentLength} characters."));

        public static Error UnknownTimeZone => Error.Validation(
            code: "TimeZone",
            description: "TimeZone must be a valid IANA time zone, e.g. Europe/Warsaw.");

        public static Error ScheduledAtWithOffset => Error.Validation(
            code: "ScheduledAt",
            description: "ScheduledAt must be a local date and time of the recipient without an offset, e.g. 2026-11-12T13:45:00.");

        public static Error ScheduledAtDoesNotExist => Error.Validation(
            code: "ScheduledAt",
            description: "ScheduledAt does not exist in the recipient's time zone because of a clock change.");

        public static Error ConcurrentModification => Error.Conflict(
            code: "Notification.ConcurrentModification",
            description: "Notification was changed by another operation. Reload it and try again.");

        public static Error AlreadySent => Error.Conflict(
            code: "Notification.AlreadySent",
            description: "Notification has already been sent.");

        public static Error InvalidRecipient(NotificationChannel channel) => Error.Validation(
            code: "Recipient",
            description: channel == NotificationChannel.Email
                ? "Recipient must be a valid e-mail address."
                : "Recipient must be a push topic of 1 to 64 letters, digits, '-' or '_'.");

        public static Error NotScheduled(NotificationStatus status) => Error.Conflict(
            code: "Notification.NotScheduled",
            description: $"Only a scheduled notification can be changed. Current status: {status}.");

        public static Error NotQueued(NotificationStatus status) => Error.Conflict(
            code: "Notification.NotQueued",
            description: $"Only a queued notification can be delivered. Current status: {status}.");
    }
}
