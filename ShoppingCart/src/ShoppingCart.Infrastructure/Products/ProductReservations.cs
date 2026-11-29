using System.Net;
using System.Text.Json;
using ErrorOr;
using ProductService.Contracts.Reservations.Request;
using Refit;
using ShoppingCart.Application.Common.Interfaces.Products;
using ShoppingCart.Domain.Carts.ValueObjects;
using ShoppingCart.Domain.Common.Errors;

namespace ShoppingCart.Infrastructure.Products;

internal sealed class ProductReservations(IReservationsApi reservationsApi) : IProductReservations
{
    private const string _outOfStockCode = "Product.OutOfStock";

    public async Task<ErrorOr<Success>> SetQuantityAsync(
        CartId cartId,
        Guid productId,
        int quantity,
        CancellationToken cancellationToken)
    {
        using var response = await reservationsApi.SetQuantityAsync(
            cartId.Value,
            productId,
            new SetReservedQuantityRequest(quantity),
            cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return Errors.Cart.ProductNotFound;
        }

        if (response.StatusCode == HttpStatusCode.Conflict && ErrorCode(response) == _outOfStockCode)
        {
            return Errors.Cart.ProductOutOfStock;
        }

        EnsureSuccess(response);

        return Result.Success;
    }

    public async Task ConfirmAsync(CartId cartId, CancellationToken cancellationToken)
    {
        using var response = await reservationsApi.ConfirmAsync(cartId.Value, cancellationToken);

        EnsureSuccess(response);
    }

    public async Task ReleaseAsync(CartId cartId, CancellationToken cancellationToken)
    {
        using var response = await reservationsApi.ReleaseAsync(cartId.Value, cancellationToken);

        EnsureSuccess(response);
    }

    // Any other failure of the product service is unexpected here and ends as a 500.
    private static void EnsureSuccess(IApiResponse response)
    {
        if (!response.IsSuccessful)
        {
            throw response.Error!;
        }
    }

    private static string? ErrorCode(IApiResponse response)
    {
        using var problem = JsonDocument.Parse(response.HasResponseError(out var error) ? error.Content ?? "{}" : "{}");

        return problem.RootElement.TryGetProperty("errorCode", out var code) ? code.GetString() : null;
    }
}
