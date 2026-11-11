using AdvancedApp.Application.Common.Exceptions;
using AdvancedApp.Application.Common.Interfaces.Persistence;
using AdvancedApp.Application.Products.Common;
using AdvancedApp.Domain.Common.Errors;
using AdvancedApp.Domain.Products;
using AdvancedApp.Domain.Products.ValueObjects;
using ErrorOr;
using MediatR;

namespace AdvancedApp.Application.Products.Command.UpdateProduct;

public sealed class UpdateProductCommandHandler(
    IProductRepository products,
    ProductNameGuard nameGuard,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateProductCommand, ErrorOr<Product>>
{
    public async Task<ErrorOr<Product>> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await products.GetByIdAsync(ProductId.Create(request.Id), cancellationToken);

        if (product is null)
        {
            return Errors.Product.NotFound;
        }

        var update = product.Update(request.Name, request.Category, request.Price, request.Quantity);

        if (update.IsError)
        {
            return update.Errors;
        }

        var nameCheck = await nameGuard.CheckAsync(product, cancellationToken);

        if (nameCheck.IsError)
        {
            return nameCheck.Errors;
        }

        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (UniqueConstraintViolationException)
        {
            return Errors.Product.NameTaken(product.Name);
        }

        return product;
    }
}
