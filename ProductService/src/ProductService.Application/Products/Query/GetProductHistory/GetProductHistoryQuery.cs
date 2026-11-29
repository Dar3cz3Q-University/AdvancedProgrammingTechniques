using ErrorOr;
using MediatR;
using ProductService.Domain.Products;

namespace ProductService.Application.Products.Query.GetProductHistory;

public sealed record GetProductHistoryQuery(Guid ProductId) : IRequest<ErrorOr<List<ProductHistoryEntry>>>;
