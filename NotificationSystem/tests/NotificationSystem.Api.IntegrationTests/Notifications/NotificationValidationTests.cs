using System.Net;
using NotificationSystem.Api.IntegrationTests.Common;
using NotificationSystem.Contracts.Notifications.Request;
using Refit;

namespace NotificationSystem.Api.IntegrationTests.Notifications;

public sealed class NotificationValidationTests(ApiFactory factory) : ApiTestBase(factory)
{
    [Theory]
    [InlineData("Email", "not-an-email")]
    [InlineData("Email", "Jan Kowalski <jan@example.com>")]
    [InlineData("Email", "")]
    [InlineData("Push", "has space")]
    [InlineData("Push", "topic!")]
    [InlineData("Push", "user@example.com")]
    public async Task InvalidRecipientForChannel_ReturnsRecipientError(string channel, string recipient)
    {
        await AssertRejected(TestData.Notification(recipient: recipient, channel: channel), "Recipient");
    }

    [Fact]
    public async Task PushTopicLongerThan64Characters_ReturnsRecipientError()
    {
        await AssertRejected(TestData.Notification(recipient: new string('a', 65), channel: "Push"), "Recipient");
    }

    [Fact]
    public async Task PushTopicOf64Characters_IsAccepted()
    {
        var response = await Notifications.CreateAsync(TestData.Notification(recipient: new string('a', 64), channel: "Push"));

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Theory]
    [InlineData("Sms")]
    [InlineData("1")]
    public async Task UnknownChannel_ReturnsOnlyChannelError(string channel)
    {
        await AssertRejected(TestData.Notification(channel: channel), "Channel");
    }

    [Theory]
    [InlineData("   ")]
    [InlineData("")]
    public async Task BlankContent_ReturnsContentError(string content)
    {
        await AssertRejected(TestData.Notification(content: content), "Content");
    }

    [Fact]
    public async Task ContentAtLengthLimit_IsAccepted()
    {
        var response = await Notifications.CreateAsync(TestData.Notification(content: new string('x', 2000)));

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task ContentOverLengthLimit_ReturnsContentError()
    {
        await AssertRejected(TestData.Notification(content: new string('x', 2001)), "Content");
    }

    [Theory]
    [InlineData("Mars/Olympus_Mons")]
    [InlineData("")]
    public async Task UnknownTimeZone_ReturnsTimeZoneError(string timeZone)
    {
        await AssertRejected(TestData.Notification(timeZone: timeZone), "TimeZone");
    }

    [Theory]
    [InlineData("Medium")]
    [InlineData("")]
    public async Task UnknownPriority_ReturnsPriorityError(string priority)
    {
        await AssertRejected(TestData.Notification(priority: priority), "Priority");
    }

    [Fact]
    public async Task ScheduledAtWithOffset_ReturnsScheduledAtError()
    {
        var scheduledAt = DateTime.SpecifyKind(TestData.FutureNoon, DateTimeKind.Utc);

        await AssertRejected(TestData.Notification(scheduledAt: scheduledAt), "ScheduledAt");
    }

    [Fact]
    public async Task ScheduledAtSkippedByClockChange_ReturnsScheduledAtError()
    {
        // Europe/Warsaw jumps from 02:00 to 03:00 on the last Sunday of March.
        var scheduledAt = new DateTime(2030, 3, 31, 2, 30, 0, DateTimeKind.Unspecified);

        await AssertRejected(TestData.Notification(timeZone: "Europe/Warsaw", scheduledAt: scheduledAt), "ScheduledAt");
    }

    [Fact]
    public async Task MissingFields_ReturnsErrorForEachField()
    {
        var response = await Notifications.CreateAsync(new CreateNotificationRequest(null!, null!, null!, null!, null!, null));

        var problem = AssertValidationProblem(response);
        problem.Errors.Keys.Should().BeEquivalentTo("Recipient", "Channel", "Content", "TimeZone", "Priority", "ScheduledAt");
    }

    [Fact]
    public async Task SeveralInvalidFields_ReturnsErrorForEachField()
    {
        var response = await Notifications.CreateAsync(
            TestData.Notification(recipient: "not-an-email", content: new string('x', 2001), timeZone: "Nowhere", priority: "Medium"));

        var problem = AssertValidationProblem(response);
        problem.Errors.Keys.Should().BeEquivalentTo("Recipient", "Content", "TimeZone", "Priority");
    }

    private async Task AssertRejected(CreateNotificationRequest request, string field)
    {
        var response = await Notifications.CreateAsync(request);

        AssertValidationProblem(response).Errors.Keys.Should().Equal(field);
    }

    private static ProblemResponse AssertValidationProblem(IApiResponse response)
    {
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var problem = ProblemResponse.From(response);
        problem.Errors.Values.SelectMany(messages => messages).Should().AllSatisfy(message => message.Should().NotBeNullOrWhiteSpace());

        return problem;
    }
}
