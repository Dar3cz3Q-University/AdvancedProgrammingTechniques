using Mapster;
using ShoppingCart.Contracts.Carts.Response;
using ShoppingCart.Domain.Carts;

namespace ShoppingCart.Api.Common.Mapping;

public sealed class CartMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Cart, CartResponse>()
            .Map(dest => dest.Id, src => src.Id.Value)
            .Map(dest => dest.Status, src => src.Status.ToString());

        config.NewConfig<CartItem, CartItemResponse>();
    }
}
