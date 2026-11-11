using ErrorOr;
using MediatR;
using NotificationSystem.Application.Common.Interfaces.Persistence;
using NotificationSystem.Application.Common.Interfaces.Scheduling;
using NotificationSystem.Domain.Common.Errors;
using NotificationSystem.Domain.Notifications;
using NotificationSystem.Domain.Notifications.ValueObjects;
using Shared.Application.Exceptions;
using Shared.Application.Persistence;

namespace NotificationSystem.Application.Notifications.Command.SendNotificationNow;

public sealed class SendNotificationNowCommandHandler(
    INotificationRepository notifications,
    IUnitOfWork unitOfWork,
    INotificationScheduler scheduler,
    TimeProvider timeProvider) : IRequestHandler<SendNotificationNowCommand, ErrorOr<Notification>>
{
    public async Task<ErrorOr<Notification>> Handle(
        SendNotificationNowCommand request,
        CancellationToken cancellationToken)
    {
        var notification = await notifications.GetByIdAsync(NotificationId.Create(request.Id), cancellationToken);

        if (notification is null)
        {
            return Errors.Notification.NotFound;
        }

        var sendNow = notification.SendNow(timeProvider.GetUtcNow());

        if (sendNow.IsError)
        {
            return sendNow.Errors;
        }

        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (ConcurrencyConflictException)
        {
            return Errors.Notification.ConcurrentModification;
        }

        scheduler.ScheduleDispatch(notification.Id, notification.DeliverAt);

        return notification;
    }
}
