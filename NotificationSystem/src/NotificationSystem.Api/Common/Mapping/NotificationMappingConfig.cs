using Mapster;
using NotificationSystem.Application.Notifications.Command.CreateNotification;
using NotificationSystem.Contracts.Notifications.Request;
using NotificationSystem.Contracts.Notifications.Response;
using NotificationSystem.Domain.Notifications;

namespace NotificationSystem.Api.Common.Mapping;

public sealed class NotificationMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<CreateNotificationRequest, CreateNotificationCommand>();

        config.NewConfig<Notification, NotificationResponse>()
            .Map(dest => dest.Id, src => src.Id.Value)
            .Map(dest => dest.Channel, src => src.Channel.ToString())
            .Map(dest => dest.TimeZone, src => src.TimeZoneId)
            .Map(dest => dest.Priority, src => src.Priority.ToString())
            .Map(dest => dest.Status, src => src.Status.ToString());
    }
}
