using AdvancedApp.Application.Common.Interfaces.Persistence;
using AdvancedApp.Domain.Common.Errors;
using AdvancedApp.Domain.Products;
using AdvancedApp.Domain.Products.ValueObjects;
using ErrorOr;
using MediatR;

namespace AdvancedApp.Application.Products.Query.GetProductHistory;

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
