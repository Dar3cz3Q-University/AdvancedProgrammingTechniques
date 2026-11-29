using ErrorOr;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Shared.Application.Exceptions;
using ShoppingCart.Application.Common.Concurrency;

namespace ShoppingCart.Application.UnitTests.Common.Concurrency;

public sealed class ConcurrencyRetryBehaviorTests
{
    [Fact]
    public async Task ConcurrencyConflict_RetriesInNewScopeUntilSaved()
    {
        var attempts = new Attempts(new ConcurrencyConflictException(), new ConcurrencyConflictException(), null);

        var result = await SendAsync(new RetriedCommand(), attempts);

        result.IsError.Should().BeFalse();
        attempts.Scopes.Should().HaveCount(3).And.OnlyHaveUniqueItems();
    }

    [Fact]
    public async Task UniqueConstraintViolation_IsRetried()
    {
        var attempts = new Attempts(new UniqueConstraintViolationException(), null);

        var result = await SendAsync(new RetriedCommand(), attempts);

        result.IsError.Should().BeFalse();
        attempts.Scopes.Should().HaveCount(2);
    }

    [Fact]
    public async Task ConflictOnEveryAttempt_ReturnsConcurrentModificationAfterFiveAttempts()
    {
        var attempts = new Attempts(Enumerable.Range(0, 5).Select(_ => new ConcurrencyConflictException()).ToArray());

        var result = await SendAsync(new RetriedCommand(), attempts);

        result.FirstError.Code.Should().Be("Cart.ConcurrentModification");
        attempts.Scopes.Should().HaveCount(5);
    }

    [Fact]
    public async Task OtherException_IsNotRetried()
    {
        var attempts = new Attempts(new InvalidOperationException(), null);

        var send = () => SendAsync(new RetriedCommand(), attempts);

        await send.Should().ThrowAsync<InvalidOperationException>();
        attempts.Scopes.Should().ContainSingle();
    }

    [Fact]
    public async Task CommandWithoutMarker_IsNotRetried()
    {
        var attempts = new Attempts(new ConcurrencyConflictException(), null);

        var send = () => SendAsync(new NotRetriedCommand(), attempts);

        await send.Should().ThrowAsync<ConcurrencyConflictException>();
        attempts.Scopes.Should().ContainSingle();
    }

    private static async Task<ErrorOr<Success>> SendAsync(IRequest<ErrorOr<Success>> command, Attempts attempts)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddApplication();
        services.AddSingleton(attempts);
        services.AddScoped<ScopeMarker>();
        services.AddTransient<IRequestHandler<RetriedCommand, ErrorOr<Success>>, RetriedCommandHandler>();
        services.AddTransient<IRequestHandler<NotRetriedCommand, ErrorOr<Success>>, NotRetriedCommandHandler>();
        await using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        return await scope.ServiceProvider.GetRequiredService<ISender>().Send(command);
    }

    public sealed record RetriedCommand : IRequest<ErrorOr<Success>>, IRetriedOnConcurrencyConflict;

    public sealed record NotRetriedCommand : IRequest<ErrorOr<Success>>;

    // Each attempt takes the next outcome: an exception to throw, or null to succeed.
    public sealed class Attempts(params Exception?[] outcomes)
    {
        private readonly Queue<Exception?> _outcomes = new(outcomes);

        public List<ScopeMarker> Scopes { get; } = [];

        public ErrorOr<Success> Next(ScopeMarker scope)
        {
            Scopes.Add(scope);
            var exception = _outcomes.Dequeue();

            return exception is null ? Result.Success : throw exception;
        }
    }

    public sealed class ScopeMarker;

    public sealed class RetriedCommandHandler(Attempts attempts, ScopeMarker scope)
        : IRequestHandler<RetriedCommand, ErrorOr<Success>>
    {
        public Task<ErrorOr<Success>> Handle(RetriedCommand request, CancellationToken cancellationToken) =>
            Task.FromResult(attempts.Next(scope));
    }

    public sealed class NotRetriedCommandHandler(Attempts attempts, ScopeMarker scope)
        : IRequestHandler<NotRetriedCommand, ErrorOr<Success>>
    {
        public Task<ErrorOr<Success>> Handle(NotRetriedCommand request, CancellationToken cancellationToken) =>
            Task.FromResult(attempts.Next(scope));
    }
}
