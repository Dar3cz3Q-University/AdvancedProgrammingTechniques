using System.Text.Json;
using NotificationSystem.Contracts.Notifications.Request;
using NotificationSystem.Contracts.Notifications.Response;
using WireMock;
using WireMock.Matchers;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;

namespace OrderService.Api.IntegrationTests.Common;

// Stands in for NotificationSystem's HTTP API: every notification is accepted, and a test can give a user's
// notification a known id or make its first attempt fail.
public sealed class NotificationSystemStub : IDisposable
{
    private const string _notificationsPath = "/api/v1/notifications";
    private const int _defaultPriority = 100;
    private const int _userPriority = 1;

    private static readonly JsonSerializerOptions _json = new(JsonSerializerDefaults.Web);

    private readonly WireMockServer _server = WireMockServer.Start();

    public NotificationSystemStub()
    {
        _server
            .Given(Request.Create().WithPath(_notificationsPath).UsingPost())
            .AtPriority(_defaultPriority)
            .RespondWith(Created(Guid.NewGuid()));
        _server
            .Given(Request.Create().WithPath(new WildcardMatcher($"{_notificationsPath}/*/send-now")).UsingPost())
            .AtPriority(_defaultPriority)
            .RespondWith(Response.Create().WithStatusCode(202));
    }

    public int Port => _server.Port;

    public Guid AcceptNotificationOf(Guid userId)
    {
        var id = Guid.NewGuid();

        _server
            .Given(NotificationOf(userId))
            .AtPriority(_userPriority)
            .RespondWith(Created(id));

        return id;
    }

    public Guid FailFirstNotificationOf(Guid userId)
    {
        var id = Guid.NewGuid();
        var scenario = $"first-notification-of-{userId}-fails";

        _server
            .Given(NotificationOf(userId))
            .AtPriority(_userPriority)
            .InScenario(scenario)
            .WillSetStateTo("failed")
            .RespondWith(Response.Create().WithStatusCode(503));
        _server
            .Given(NotificationOf(userId))
            .AtPriority(_userPriority)
            .InScenario(scenario)
            .WhenStateIs("failed")
            .WillSetStateTo("failed")
            .RespondWith(Created(id));

        return id;
    }

    public IReadOnlyList<CreateNotificationRequest> NotificationsOf(Guid userId) =>
        Requests(_notificationsPath)
            .Select(request => JsonSerializer.Deserialize<CreateNotificationRequest>(request.Body!, _json)!)
            .Where(notification => notification.Recipient == userId.ToString())
            .ToList();

    public bool WasSentNow(Guid notificationId) => Requests($"{_notificationsPath}/{notificationId}/send-now").Any();

    public void Dispose() => _server.Stop();

    private static IRequestBuilder NotificationOf(Guid userId) =>
        Request.Create().WithPath(_notificationsPath).UsingPost().WithBody(new WildcardMatcher($"*{userId}*"));

    private static IResponseBuilder Created(Guid id) =>
        Response.Create().WithStatusCode(201).WithBodyAsJson(new NotificationResponse(
            id,
            "recipient",
            "Push",
            "content",
            "UTC",
            "High",
            "Scheduled",
            DateTimeOffset.UtcNow,
            DateTimeOffset.UtcNow,
            0,
            DateTimeOffset.UtcNow,
            null));

    private IEnumerable<IRequestMessage> Requests(string path) =>
        _server.LogEntries
            .Select(entry => entry.RequestMessage)
            .OfType<IRequestMessage>()
            .Where(request => request.Method == "POST" && request.Path == path)
            .OrderBy(request => request.DateTime);
}
