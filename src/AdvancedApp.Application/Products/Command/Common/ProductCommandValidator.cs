using AdvancedApp.Domain.Common.Errors;
using AdvancedApp.Domain.Products;
using FluentValidation;

namespace AdvancedApp.Application.Products.Command.Common;

public abstract class ProductCommandValidator<TCommand> : AbstractValidator<TCommand>
    where TCommand : IProductCommand
{
    protected ProductCommandValidator()
    {
        RuleFor(command => command.Name)
            .Must(ProductRules.HasValidNameLength)
            .WithMessage(Errors.Product.InvalidNameLength.Description)
            .Must(ProductRules.HasValidNameCharacters)
            .WithMessage(Errors.Product.InvalidNameCharacters.Description);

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
