using ProductService.Application.Common.Interfaces.Persistence;
using ProductService.Application.Products.Command.Common;

namespace ProductService.Application.Products.Command.CreateProduct;

public sealed class CreateProductCommandValidator(IForbiddenPhraseRepository forbiddenPhrases)
    : ProductCommandValidator<CreateProductCommand>(forbiddenPhrases);
