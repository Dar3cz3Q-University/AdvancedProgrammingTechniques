using AdvancedApp.Domain.Products;
using ErrorOr;
using MediatR;

namespace AdvancedApp.Application.Products.Query.GetProductHistory;

public sealed record GetProductHistoryQuery(Guid ProductId) : IRequest<ErrorOr<List<ProductHistoryEntry>>>;
