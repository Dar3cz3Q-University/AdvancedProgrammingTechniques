using ErrorOr;
using MediatR;
using ProductService.Application.Products.Command.Common;
using ProductService.Domain.Products;

namespace ProductService.Application.Products.Command.UpdateProduct;

public sealed record UpdateProductCommand(Guid Id, string Name, string Category, decimal Price, int Quantity)
    : IRequest<ErrorOr<Product>>, IProductCommand;
