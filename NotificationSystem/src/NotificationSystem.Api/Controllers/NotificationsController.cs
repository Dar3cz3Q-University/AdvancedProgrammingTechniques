using Asp.Versioning;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using NotificationSystem.Application.Notifications.Command.CancelNotification;
using NotificationSystem.Application.Notifications.Command.CreateNotification;
using NotificationSystem.Application.Notifications.Command.SendNotificationNow;
using NotificationSystem.Application.Notifications.Query.GetNotification;
using NotificationSystem.Application.Notifications.Query.ListNotifications;
using NotificationSystem.Contracts.Notifications.Request;
using NotificationSystem.Contracts.Notifications.Response;
using Shared.Api.Controllers;

namespace NotificationSystem.Api.Controllers;

[ApiVersion(1)]
[Route("api/v{version:apiVersion}/notifications")]
public sealed class NotificationsController(ISender sender, IMapper mapper) : ApiController
{
    [HttpGet]
    [ProducesResponseType<List<NotificationResponse>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        var notifications = await sender.Send(new ListNotificationsQuery(), cancellationToken);

        return Ok(mapper.Map<List<NotificationResponse>>(notifications));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<NotificationResponse>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var notification = await sender.Send(new GetNotificationQuery(id), cancellationToken);

        return notification.Match(value => Ok(mapper.Map<NotificationResponse>(value)), Problem);
    }

    [HttpPost]
    [ProducesResponseType<NotificationResponse>(StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(CreateNotificationRequest request, CancellationToken cancellationToken)
    {
        var command = mapper.Map<CreateNotificationCommand>(request);
        var notification = await sender.Send(command, cancellationToken);

        return notification.Match(
            value => CreatedAtAction(nameof(GetById), new { id = value.Id.Value }, mapper.Map<NotificationResponse>(value)),
            Problem);
    }

    [HttpPost("{id:guid}/send-now")]
    [ProducesResponseType<NotificationResponse>(StatusCodes.Status202Accepted)]
    public async Task<IActionResult> SendNow(Guid id, CancellationToken cancellationToken)
    {
        var notification = await sender.Send(new SendNotificationNowCommand(id), cancellationToken);

        return notification.Match(
            value => AcceptedAtAction(nameof(GetById), new { id = value.Id.Value }, mapper.Map<NotificationResponse>(value)),
            Problem);
    }

    [HttpPost("{id:guid}/cancel")]
    [ProducesResponseType<NotificationResponse>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var notification = await sender.Send(new CancelNotificationCommand(id), cancellationToken);

        return notification.Match(value => Ok(mapper.Map<NotificationResponse>(value)), Problem);
    }
}
