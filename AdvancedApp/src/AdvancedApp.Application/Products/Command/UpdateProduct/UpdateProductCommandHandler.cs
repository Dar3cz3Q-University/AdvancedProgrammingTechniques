using AdvancedApp.Application.Common.Interfaces.Persistence;
using AdvancedApp.Domain.Common.Errors;
using AdvancedApp.Domain.Products;
using AdvancedApp.Domain.Products.ValueObjects;
using ErrorOr;
using MediatR;
using Shared.Application.Exceptions;
using Shared.Application.Persistence;

namespace AdvancedApp.Application.Products.Command.UpdateProduct;

public sealed class UpdateProductCommandHandler(IProductRepository products, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateProductCommand, ErrorOr<Product>>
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

        if (await products.IsNameTakenAsync(product.Name, product.Id, cancellationToken))
        {
            return Errors.Product.NameTaken(product.Name);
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
