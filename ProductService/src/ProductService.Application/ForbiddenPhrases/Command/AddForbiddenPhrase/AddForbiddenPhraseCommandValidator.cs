using FluentValidation;
using ProductService.Domain.Common.Errors;
using ProductService.Domain.ForbiddenPhrases;

namespace ProductService.Application.ForbiddenPhrases.Command.AddForbiddenPhrase;

public sealed class AddForbiddenPhraseCommandValidator : AbstractValidator<AddForbiddenPhraseCommand>
{
    public AddForbiddenPhraseCommandValidator()
    {
        RuleFor(command => command.Text)
            .Must(ForbiddenPhrase.HasValidText)
            .WithMessage(Errors.ForbiddenPhrase.InvalidText.Description);
    }
}
