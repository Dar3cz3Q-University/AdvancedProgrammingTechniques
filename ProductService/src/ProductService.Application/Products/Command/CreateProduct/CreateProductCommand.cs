using ProductService.Application.Products.Command.Common;
using ProductService.Domain.Products;
using ErrorOr;
using MediatR;

namespace ProductService.Application.Products.Command.CreateProduct;

public sealed record CreateProductCommand(string Name, string Category, decimal Price, int Quantity)
    : IRequest<ErrorOr<Product>>, IProductCommand;
