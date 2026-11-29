using ErrorOr;
using MediatR;
using ProductService.Application.Common.Interfaces.Persistence;
using ProductService.Domain.Common.Errors;
using ProductService.Domain.Products;
using ProductService.Domain.Products.ValueObjects;

namespace ProductService.Application.Products.Query.GetProductHistory;

public sealed class GetProductHistoryQueryHandler(IProductRepository products)
    : IRequestHandler<GetProductHistoryQuery, ErrorOr<List<ProductHistoryEntry>>>
{
    public async Task<ErrorOr<List<ProductHistoryEntry>>> Handle(
        GetProductHistoryQuery request,
        CancellationToken cancellationToken)
    {
        var history = await products.ListHistoryAsync(ProductId.Create(request.ProductId), cancellationToken);

        if (history.Count == 0)
        {
            return Errors.Product.NotFound;
        }

        return history.ToList();
    }
}
