using AdvancedApp.Application.Common.Exceptions;
using AdvancedApp.Application.Common.Interfaces.Persistence;
using AdvancedApp.Application.Products.Common;
using AdvancedApp.Domain.Common.Errors;
using AdvancedApp.Domain.Products;
using ErrorOr;
using MediatR;

namespace AdvancedApp.Application.Products.Command.CreateProduct;

public sealed class CreateProductCommandHandler(
    IProductRepository products,
    ProductNameGuard nameGuard,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateProductCommand, ErrorOr<Product>>
{
    public async Task<ErrorOr<Product>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = Product.Create(request.Name, request.Category, request.Price, request.Quantity);

        if (product.IsError)
        {
            return product.Errors;
        }

        var nameCheck = await nameGuard.CheckAsync(product.Value, cancellationToken);

        if (nameCheck.IsError)
        {
            return nameCheck.Errors;
        }

        products.Add(product.Value);

        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (UniqueConstraintViolationException)
        {
            return Errors.Product.NameTaken(product.Value.Name);
        }

        return product;
    }
}
