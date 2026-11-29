using ProductService.Application.Common.Interfaces.Persistence;
using ProductService.Application.Products.Command.Common;

namespace ProductService.Application.Products.Command.UpdateProduct;

public sealed class UpdateProductCommandValidator(IForbiddenPhraseRepository forbiddenPhrases)
    : ProductCommandValidator<UpdateProductCommand>(forbiddenPhrases);
