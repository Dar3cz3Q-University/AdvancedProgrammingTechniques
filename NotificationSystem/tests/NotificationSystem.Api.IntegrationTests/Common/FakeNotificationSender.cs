using System.Collections.Concurrent;
using NotificationSystem.Application.Common.Interfaces.Delivery;
using NotificationSystem.Domain.Notifications;

namespace NotificationSystem.Api.IntegrationTests.Common;

// Shared by all tests running in parallel, so everything is tracked per notification id.
public sealed class FakeNotificationSender(NotificationChannel channel) : INotificationSender
{
    private readonly ConcurrentDictionary<Guid, int> _failuresLeft = new();
    private readonly ConcurrentQueue<Guid> _sent = new();

    public NotificationChannel Channel => channel;

    public IReadOnlyCollection<Guid> Sent => _sent;

    public void FailNextAttempts(Guid notificationId, int count) => _failuresLeft[notificationId] = count;

    public Task SendAsync(Notification notification, CancellationToken cancellationToken)
    {
        var id = notification.Id.Value;

        if (_failuresLeft.TryGetValue(id, out var failuresLeft) && failuresLeft > 0)
        {
            _failuresLeft[id] = failuresLeft - 1;

            throw new InvalidOperationException("Simulated delivery failure.");
        }

        _sent.Enqueue(id);

        return Task.CompletedTask;
    }
}
