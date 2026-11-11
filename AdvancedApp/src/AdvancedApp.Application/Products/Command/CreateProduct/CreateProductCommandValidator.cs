using AdvancedApp.Application.Common.Interfaces.Persistence;
using AdvancedApp.Application.Products.Command.Common;

namespace AdvancedApp.Application.Products.Command.CreateProduct;

public sealed class CreateProductCommandValidator(IForbiddenPhraseRepository forbiddenPhrases)
    : ProductCommandValidator<CreateProductCommand>(forbiddenPhrases);
