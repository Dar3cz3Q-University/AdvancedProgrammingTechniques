using AdvancedApp.Application.Common.Interfaces.Persistence;
using AdvancedApp.Application.Products.Command.Common;

namespace AdvancedApp.Application.Products.Command.UpdateProduct;

public sealed class UpdateProductCommandValidator(IForbiddenPhraseRepository forbiddenPhrases)
    : ProductCommandValidator<UpdateProductCommand>(forbiddenPhrases);
