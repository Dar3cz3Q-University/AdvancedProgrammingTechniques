using Mapster;
using OrderService.Contracts.Orders.Response;
using OrderService.Domain.Orders;

namespace OrderService.Api.Common.Mapping;

public sealed class OrderMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Order, OrderResponse>()
            .Map(dest => dest.Id, src => src.Id.Value);

        config.NewConfig<OrderItem, OrderItemResponse>();
    }
}
