using System.Net;
using Hangfire;
using Hangfire.Storage;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Refit;
using ShoppingCart.Api.IntegrationTests.Common;
using ShoppingCart.Application.Carts.Command.ExpireCart;
using ShoppingCart.Application.Carts.Command.ExpireInactiveCarts;
using ShoppingCart.Contracts.Carts.Request;
using ShoppingCart.Contracts.Carts.Response;
using ShoppingCart.Domain.Carts;
using ShoppingCart.Domain.Carts.ValueObjects;
using ShoppingCart.Infrastructure.Persistence;
using ShoppingCart.Infrastructure.Scheduling;

namespace ShoppingCart.Api.IntegrationTests.Carts;

// The Hangfire server is off in the tests, so the jobs' commands are run directly and enqueued jobs are
// checked in Hangfire's storage.
public sealed class CartExpirationTests(ApiFactory factory) : ApiTestBase(factory)
{
    private const int _maxJobs = 10_000;

    [Fact]
    public async Task ExpireInactiveCarts_EnqueuesOnlyCartsInactiveForTimeout()
    {
        var inactive = await CreateCartWithItemAsync();
        await MakeInactiveAsync(inactive.Id);
        var active = (await Carts.CreateAsync(Guid.NewGuid())).Content!;

        await SendAsync(new ExpireInactiveCartsCommand());

        var enqueued = EnqueuedExpirations();
        enqueued.Should().Contain(inactive.Id);
        enqueued.Should().NotContain(active.Id);
    }

    [Fact]
    public async Task ExpireCart_InactiveCart_ReleasesReservationAndDeletesCart()
    {
        var cart = await CreateCartWithItemAsync();
        await MakeInactiveAsync(cart.Id);

        var result = await SendAsync(new ExpireCartCommand(cart.Id));

        result.IsError.Should().BeFalse();
        ProductService.WasReleased(cart.Id).Should().BeTrue();
        (await Carts.GetAsync(cart.Id, UserId)).StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await Carts.CreateAsync(UserId)).StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task ExpireCart_RecentlyChangedCart_StaysOpen()
    {
        var cart = await CreateCartWithItemAsync();

        var result = await SendAsync(new ExpireCartCommand(cart.Id));

        result.FirstError.Code.Should().Be("Cart.StillActive");
        ProductService.WasReleased(cart.Id).Should().BeFalse();
        (await Carts.GetAsync(cart.Id, UserId)).Content!.Status.Should().Be("Open");
    }

    [Fact]
    public async Task ExpireCart_CheckedOutCart_IsKept()
    {
        var cart = await CreateCartWithItemAsync();
        await Carts.CheckOutAsync(cart.Id, UserId);
        await MakeInactiveAsync(cart.Id);

        await SendAsync(new ExpireCartCommand(cart.Id));

        ProductService.WasReleased(cart.Id).Should().BeFalse();
        (await Carts.GetAsync(cart.Id, UserId)).Content!.Status.Should().Be("CheckedOut");
    }

    [Fact]
    public async Task ExpireCart_ReleaseFails_KeepsCartExpiredAndLockedForNextAttempt()
    {
        var cart = await CreateCartWithItemAsync();
        await MakeInactiveAsync(cart.Id);
        ProductService.FailReleaseOf(cart.Id);

        var expire = () => SendAsync(new ExpireCartCommand(cart.Id));

        await expire.Should().ThrowAsync<ApiException>();
        (await Carts.GetAsync(cart.Id, UserId)).Content!.Status.Should().Be("Expired");
        var add = await Carts.AddItemAsync(cart.Id, new AddCartItemRequest(ProductService.AddProduct().Id), UserId);
        ProblemResponse.From(add).ErrorCode.Should().Be("Cart.NotOpen");
        await SendAsync(new ExpireInactiveCartsCommand());
        EnqueuedExpirations().Should().Contain(cart.Id);
    }

    [Fact]
    public void ExpireInactiveCarts_IsRegisteredToRunEveryMinute()
    {
        using var connection = Factory.Services.GetRequiredService<JobStorage>().GetConnection();

        var recurring = connection.GetRecurringJobs().SingleOrDefault(job => job.Id == ExpireInactiveCartsJob.Id);

        recurring.Should().NotBeNull();
        recurring!.Cron.Should().Be(Cron.Minutely());
    }

    private async Task<CartResponse> CreateCartWithItemAsync()
    {
        var cart = await CreateCartAsync();
        await Carts.AddItemAsync(cart.Id, new AddCartItemRequest(ProductService.AddProduct().Id), UserId);

        return cart;
    }

    // Carts can't be made inactive through the API, so their last change is moved back in the database.
    private async Task MakeInactiveAsync(Guid cartId)
    {
        using var scope = Factory.Services.CreateScope();
        var id = CartId.Create(cartId);
        var inactiveSince = DateTimeOffset.UtcNow - Cart.InactivityTimeout - TimeSpan.FromMinutes(1);

        var updated = await scope.ServiceProvider.GetRequiredService<AppDbContext>().Carts
            .Where(cart => cart.Id == id)
            .ExecuteUpdateAsync(setters => setters.SetProperty(cart => cart.UpdatedAt, inactiveSince));

        updated.Should().Be(1);
    }

    private async Task<TResponse> SendAsync<TResponse>(IRequest<TResponse> command)
    {
        using var scope = Factory.Services.CreateScope();

        return await scope.ServiceProvider.GetRequiredService<ISender>().Send(command);
    }

    private List<Guid> EnqueuedExpirations() =>
        Factory.Services.GetRequiredService<JobStorage>().GetMonitoringApi()
            .EnqueuedJobs("default", 0, _maxJobs)
            .Select(job => job.Value.Job)
            .Where(job => job?.Type == typeof(ExpireCartJob))
            .Select(job => (Guid)job!.Args[0])
            .ToList();
}
