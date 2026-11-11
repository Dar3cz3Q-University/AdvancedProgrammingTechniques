using AdvancedApp.Application.Products.Command.Common;
using AdvancedApp.Domain.Products;
using ErrorOr;
using MediatR;

namespace AdvancedApp.Application.Products.Command.CreateProduct;

public sealed record CreateProductCommand(string Name, string Category, decimal Price, int Quantity)
    : IRequest<ErrorOr<Product>>, IProductCommand;
