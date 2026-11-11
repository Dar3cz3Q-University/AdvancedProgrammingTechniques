using ErrorOr;
using MediatR;
using NotificationSystem.Application.Common.Interfaces.Messaging;
using NotificationSystem.Application.Common.Interfaces.Persistence;
using NotificationSystem.Domain.Common.Errors;
using NotificationSystem.Domain.Notifications.ValueObjects;
using Shared.Application.Exceptions;
using Shared.Application.Persistence;

namespace NotificationSystem.Application.Notifications.Command.DispatchNotification;

public sealed class DispatchNotificationCommandHandler(
    INotificationRepository notifications,
    INotificationQueue queue,
    IUnitOfWork unitOfWork) : IRequestHandler<DispatchNotificationCommand, ErrorOr<Success>>
{
    public async Task<ErrorOr<Success>> Handle(DispatchNotificationCommand request, CancellationToken cancellationToken)
    {
        var notification = await notifications.GetByIdAsync(NotificationId.Create(request.Id), cancellationToken);

        if (notification is null)
        {
            return Errors.Notification.NotFound;
        }

        // Already dispatched or cancelled: a duplicate or stale job has nothing to do.
        if (notification.Enqueue().IsError)
        {
            return Result.Success;
        }

        await queue.EnqueueAsync(notification, cancellationToken);

        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (ConcurrencyConflictException)
        {
            // Another job dispatched the same notification at the same moment.
            return Result.Success;
        }

        return Result.Success;
    }
}
