using AdvancedApp.Application.Common.Interfaces.Persistence;
using AdvancedApp.Domain.Common.Errors;
using AdvancedApp.Domain.Products;
using ErrorOr;
using MediatR;
using Shared.Application.Exceptions;
using Shared.Application.Persistence;

namespace AdvancedApp.Application.Products.Command.CreateProduct;

public sealed class CreateProductCommandHandler(IProductRepository products, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateProductCommand, ErrorOr<Product>>
{
    public async Task<ErrorOr<Product>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = Product.Create(request.Name, request.Category, request.Price, request.Quantity);

        if (product.IsError)
        {
            return product.Errors;
        }

        if (await products.IsNameTakenAsync(product.Value.Name, product.Value.Id, cancellationToken))
        {
            return Errors.Product.NameTaken(product.Value.Name);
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
