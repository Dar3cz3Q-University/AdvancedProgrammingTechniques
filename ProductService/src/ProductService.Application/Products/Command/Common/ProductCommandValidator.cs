using ProductService.Application.Common.Interfaces.Persistence;
using ProductService.Domain.Common.Errors;
using ProductService.Domain.Products;
using FluentValidation;

namespace ProductService.Application.Products.Command.Common;

public abstract class ProductCommandValidator<TCommand> : AbstractValidator<TCommand>
    where TCommand : IProductCommand
{
    protected ProductCommandValidator(IForbiddenPhraseRepository forbiddenPhrases)
    {
        RuleFor(command => command.Name)
            .Must(ProductRules.HasValidNameLength)
            .WithMessage(Errors.Product.InvalidNameLength.Description)
            .Must(ProductRules.HasValidNameCharacters)
            .WithMessage(Errors.Product.InvalidNameCharacters.Description)
            .CustomAsync(async (name, context, cancellationToken) =>
            {
                var phrases = await forbiddenPhrases.ListAsync(cancellationToken);

                foreach (var phrase in phrases.Where(phrase => phrase.IsContainedIn(name)))
                {
                    context.AddFailure(Errors.Product.NameForbidden(phrase.Text).Description);
                }
            });

        RuleFor(command => command.Category)
            .Must(category => ProductRules.TryParseCategory(category, out _))
            .WithMessage(Errors.Product.UnknownCategory.Description);

        RuleFor(command => command.Price)
            .Must(ProductRules.HasValidPricePrecision)
            .WithMessage(Errors.Product.InvalidPricePrecision.Description);

        RuleFor(command => command.Quantity)
            .Must(ProductRules.HasValidQuantity)
            .WithMessage(Errors.Product.NegativeQuantity.Description);

        RuleFor(command => command.Price)
            .Custom((price, context) =>
            {
                if (ProductRules.TryParseCategory(context.InstanceToValidate.Category, out var category)
                    && !ProductRules.IsPriceInRange(category, price))
                {
                    context.AddFailure(Errors.Product.PriceOutOfRange(category).Description);
                }
            });
    }
}
