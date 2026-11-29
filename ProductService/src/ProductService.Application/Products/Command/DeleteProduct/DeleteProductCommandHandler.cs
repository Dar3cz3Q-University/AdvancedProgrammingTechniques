using ProductService.Application.Common.Interfaces.Persistence;
using ProductService.Domain.Common.Errors;
using ProductService.Domain.Products.ValueObjects;
using ErrorOr;
using MediatR;
using Shared.Application.Persistence;

namespace ProductService.Application.Products.Command.DeleteProduct;

public sealed class DeleteProductCommandHandler(IProductRepository products, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteProductCommand, ErrorOr<Deleted>>
{
    public async Task<ErrorOr<Deleted>> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await products.GetByIdAsync(ProductId.Create(request.Id), cancellationToken);

        if (product is null)
        {
            return Errors.Product.NotFound;
        }

        products.Remove(product);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Deleted;
    }
}
