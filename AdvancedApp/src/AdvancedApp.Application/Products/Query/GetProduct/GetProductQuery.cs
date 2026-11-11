using AdvancedApp.Domain.Products;
using ErrorOr;
using MediatR;

namespace AdvancedApp.Application.Products.Query.GetProduct;

public sealed record GetProductQuery(Guid Id) : IRequest<ErrorOr<Product>>;
