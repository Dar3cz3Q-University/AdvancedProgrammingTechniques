using AdvancedApp.Application.Common.Interfaces.Persistence;
using AdvancedApp.Domain.Common.Errors;
using AdvancedApp.Domain.Products;
using ErrorOr;

namespace AdvancedApp.Application.Products.Common;

public sealed class ProductNameGuard(IProductRepository products, IForbiddenPhraseRepository forbiddenPhrases)
{
    public async Task<ErrorOr<Success>> CheckAsync(Product product, CancellationToken cancellationToken)
    {
        var phrases = await forbiddenPhrases.ListAsync(cancellationToken);
        var errors = phrases
            .Where(phrase => phrase.IsContainedIn(product.Name))
            .Select(phrase => Errors.Product.NameForbidden(phrase.Text))
            .ToList();

        if (errors.Count != 0)
        {
            return errors;
        }

        if (await products.IsNameTakenAsync(product.Name, product.Id, cancellationToken))
        {
            return Errors.Product.NameTaken(product.Name);
        }

        return Result.Success;
    }
}
