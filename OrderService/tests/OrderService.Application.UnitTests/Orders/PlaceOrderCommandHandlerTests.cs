using OrderService.Application.Orders.Command.PlaceOrder;
using OrderService.Application.UnitTests.Common;
using OrderService.Domain.Orders;

namespace OrderService.Application.UnitTests.Orders;

public sealed class PlaceOrderCommandHandlerTests
{
    private readonly FakeOrderRepository _orders = new();
    private readonly FakeUnitOfWork _unitOfWork = new();

    [Fact]
    public async Task Handle_NewCart_PlacesAndSavesOrder()
    {
        var command = Command();

        var result = await Handler().Handle(command, TestContext.Current.CancellationToken);

        result.IsError.Should().BeFalse();
        result.Value.Should().BeEquivalentTo(new
        {
            command.CartId,
            command.UserId,
            Items = new[] { new { Name = "Keyboard", UnitPrice = 100m, Quantity = 2, Subtotal = 200m } },
            Total = 200m,
        });
        _orders.Added.Should().ContainSingle().Which.Should().BeSameAs(result.Value);
        _unitOfWork.Saves.Should().Be(1);
    }

    [Fact]
    public async Task Handle_CartAlreadyOrdered_ReturnsExistingOrderWithoutSaving()
    {
        var command = Command();
        var existing = Order.Place(command.CartId, command.UserId, [], command.PlacedAt);
        _orders.Add(existing);
        _orders.Added.Clear();

        var result = await Handler().Handle(command, TestContext.Current.CancellationToken);

        result.Value.Should().BeSameAs(existing);
        _orders.Added.Should().BeEmpty();
        _unitOfWork.Saves.Should().Be(0);
    }

    private static PlaceOrderCommand Command() => new(
        Guid.NewGuid(),
        Guid.NewGuid(),
        [new PlaceOrderItem(Guid.NewGuid(), "Keyboard", 100m, 2)],
        DateTimeOffset.UtcNow);

    private PlaceOrderCommandHandler Handler() => new(_orders, _unitOfWork);
}
