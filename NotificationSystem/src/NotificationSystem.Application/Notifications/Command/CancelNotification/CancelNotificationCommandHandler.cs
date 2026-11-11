using ErrorOr;
using MediatR;
using NotificationSystem.Application.Common.Interfaces.Persistence;
using NotificationSystem.Domain.Common.Errors;
using NotificationSystem.Domain.Notifications;
using NotificationSystem.Domain.Notifications.ValueObjects;
using Shared.Application.Exceptions;
using Shared.Application.Persistence;

namespace NotificationSystem.Application.Notifications.Command.CancelNotification;

public sealed class CancelNotificationCommandHandler(INotificationRepository notifications, IUnitOfWork unitOfWork)
    : IRequestHandler<CancelNotificationCommand, ErrorOr<Notification>>
{
    public async Task<ErrorOr<Notification>> Handle(
        CancelNotificationCommand request,
        CancellationToken cancellationToken)
    {
        var notification = await notifications.GetByIdAsync(NotificationId.Create(request.Id), cancellationToken);

        if (notification is null)
        {
            return Errors.Notification.NotFound;
        }

        var cancel = notification.Cancel();

        if (cancel.IsError)
        {
            return cancel.Errors;
        }

        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (ConcurrencyConflictException)
        {
            return Errors.Notification.ConcurrentModification;
        }

        return notification;
    }
}
