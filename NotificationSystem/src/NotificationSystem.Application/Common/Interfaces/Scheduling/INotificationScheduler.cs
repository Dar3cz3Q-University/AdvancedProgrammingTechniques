using NotificationSystem.Domain.Notifications.ValueObjects;

namespace NotificationSystem.Application.Common.Interfaces.Scheduling;

public interface INotificationScheduler
{
    void ScheduleDispatch(NotificationId id, DateTimeOffset at);
}
