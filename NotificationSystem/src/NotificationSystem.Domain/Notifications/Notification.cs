using ErrorOr;
using NotificationSystem.Domain.Common.Errors;
using NotificationSystem.Domain.Notifications.ValueObjects;
using Shared.Domain.Models;

namespace NotificationSystem.Domain.Notifications;

public sealed class Notification : Entity<NotificationId>
{
    private Notification(
        NotificationId id,
        string recipient,
        NotificationChannel channel,
        string content,
        string timeZoneId,
        NotificationPriority priority,
        DateTimeOffset scheduledAt,
        DateTimeOffset deliverAt,
        DateTimeOffset createdAt)
        : base(id)
    {
        Recipient = recipient;
        Channel = channel;
        Content = content;
        TimeZoneId = timeZoneId;
        Priority = priority;
        ScheduledAt = scheduledAt;
        DeliverAt = deliverAt;
        CreatedAt = createdAt;
        Status = NotificationStatus.Scheduled;
    }

    public string Recipient { get; private set; }

    public NotificationChannel Channel { get; private set; }

    public string Content { get; private set; }

    public string TimeZoneId { get; private set; }

    public NotificationPriority Priority { get; private set; }

    public DateTimeOffset ScheduledAt { get; private set; }

    public DateTimeOffset DeliverAt { get; private set; }

    public NotificationStatus Status { get; private set; }

    public int Attempts { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? SentAt { get; private set; }

    public static ErrorOr<Notification> Create(
        string recipient,
        string channel,
        string content,
        string timeZoneId,
        string priority,
        DateTimeOffset scheduledAt,
        QuietHours quietHours,
        DateTimeOffset now)
    {
        var errors = new List<Error>();

        if (!NotificationRules.TryParseChannel(channel, out var parsedChannel))
        {
            errors.Add(Errors.Notification.UnknownChannel);
        }
        else if (!NotificationRules.IsValidRecipient(parsedChannel, recipient))
        {
            errors.Add(Errors.Notification.InvalidRecipient(parsedChannel));
        }

        if (!NotificationRules.HasValidContent(content))
        {
            errors.Add(Errors.Notification.InvalidContent);
        }

        if (!NotificationRules.TryFindTimeZone(timeZoneId, out var timeZone))
        {
            errors.Add(Errors.Notification.UnknownTimeZone);
        }

        if (!NotificationRules.TryParsePriority(priority, out var parsedPriority))
        {
            errors.Add(Errors.Notification.UnknownPriority);
        }

        if (errors.Count != 0 || timeZone is null)
        {
            return errors;
        }

        var earliest = scheduledAt > now ? scheduledAt : now;
        var deliverAt = quietHours.NextAllowedMoment(earliest, timeZone);

        return new Notification(
            NotificationId.CreateUnique(),
            recipient,
            parsedChannel,
            content,
            timeZoneId,
            parsedPriority,
            scheduledAt.ToUniversalTime(),
            deliverAt.ToUniversalTime(),
            now.ToUniversalTime());
    }

    public ErrorOr<Success> Cancel()
    {
        if (Status != NotificationStatus.Scheduled)
        {
            return Errors.Notification.NotScheduled(Status);
        }

        Status = NotificationStatus.Cancelled;

        return Result.Success;
    }

    public ErrorOr<Success> Enqueue()
    {
        if (Status != NotificationStatus.Scheduled)
        {
            return Errors.Notification.NotScheduled(Status);
        }

        Status = NotificationStatus.Queued;

        return Result.Success;
    }

    public ErrorOr<Success> SendNow(DateTimeOffset now)
    {
        if (Status != NotificationStatus.Scheduled)
        {
            return Errors.Notification.NotScheduled(Status);
        }

        DeliverAt = now.ToUniversalTime();
        Status = NotificationStatus.Queued;

        return Result.Success;
    }

    public ErrorOr<Success> MarkSent(DateTimeOffset now)
    {
        if (Status == NotificationStatus.Sent)
        {
            return Errors.Notification.AlreadySent;
        }

        if (Status != NotificationStatus.Queued)
        {
            return Errors.Notification.NotQueued(Status);
        }

        Attempts++;
        SentAt = now.ToUniversalTime();
        Status = NotificationStatus.Sent;

        return Result.Success;
    }

    public ErrorOr<Success> RecordFailedAttempt()
    {
        if (Status != NotificationStatus.Queued)
        {
            return Errors.Notification.NotQueued(Status);
        }

        Attempts++;

        if (Attempts >= NotificationRules.MaxDeliveryAttempts)
        {
            Status = NotificationStatus.Failed;
        }

        return Result.Success;
    }
}
