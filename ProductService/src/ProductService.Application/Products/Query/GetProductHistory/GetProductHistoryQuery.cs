using ProductService.Domain.Products;
using ErrorOr;
using MediatR;

namespace ProductService.Application.Products.Query.GetProductHistory;

public sealed record GetProductHistoryQuery(Guid ProductId) : IRequest<ErrorOr<List<ProductHistoryEntry>>>;
