using ErrorOr;
using MediatR;
using Microsoft.Extensions.Logging;
using NotificationSystem.Application.Common.Interfaces.Delivery;
using NotificationSystem.Application.Common.Interfaces.Persistence;
using NotificationSystem.Domain.Common.Errors;
using NotificationSystem.Domain.Notifications;
using NotificationSystem.Domain.Notifications.ValueObjects;
using Shared.Application.Exceptions;
using Shared.Application.Persistence;

namespace NotificationSystem.Application.Notifications.Command.DeliverNotification;

public sealed partial class DeliverNotificationCommandHandler(
    INotificationRepository notifications,
    IEnumerable<INotificationSender> senders,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider,
    ILogger<DeliverNotificationCommandHandler> logger) : IRequestHandler<DeliverNotificationCommand, ErrorOr<Success>>
{
    public async Task<ErrorOr<Success>> Handle(DeliverNotificationCommand request, CancellationToken cancellationToken)
    {
        var notification = await notifications.GetByIdAsync(NotificationId.Create(request.Id), cancellationToken);

        if (notification is null)
        {
            return Errors.Notification.NotFound;
        }

        // Already sent or failed: a redelivered message has nothing to do.
        if (notification.StartDeliveryAttempt().IsError)
        {
            return Result.Success;
        }

        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (ConcurrencyConflictException)
        {
            // Another worker instance claimed this attempt at the same moment.
            return Result.Success;
        }

        var sender = senders.Single(sender => sender.Channel == notification.Channel);

        try
        {
            await sender.SendAsync(notification, cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            notification.MarkAttemptFailed();
            await unitOfWork.SaveChangesAsync(cancellationToken);
            LogAttemptFailed(logger, exception, notification.Id.Value, notification.Attempts, notification.Status);

            if (notification.Status == NotificationStatus.Failed)
            {
                return Result.Success;
            }

            // The message broker retries the delivery.
            throw;
        }

        notification.MarkSent(timeProvider.GetUtcNow());
        await unitOfWork.SaveChangesAsync(cancellationToken);
        LogSent(logger, notification.Id.Value, notification.Channel, notification.Attempts);

        return Result.Success;
    }

    [LoggerMessage(
        Level = LogLevel.Warning,
        Message = "Delivery of notification {NotificationId} failed (attempt {Attempt}, status {Status})")]
    private static partial void LogAttemptFailed(
        ILogger logger,
        Exception exception,
        Guid notificationId,
        int attempt,
        NotificationStatus status);

    [LoggerMessage(Level = LogLevel.Information, Message = "Notification {NotificationId} sent via {Channel} (attempt {Attempt})")]
    private static partial void LogSent(ILogger logger, Guid notificationId, NotificationChannel channel, int attempt);
}
