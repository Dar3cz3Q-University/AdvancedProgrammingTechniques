using AdvancedApp.Domain.Common.Errors;
using AdvancedApp.Domain.ForbiddenPhrases;
using FluentValidation;

namespace AdvancedApp.Application.ForbiddenPhrases.Command.AddForbiddenPhrase;

public sealed class AddForbiddenPhraseCommandValidator : AbstractValidator<AddForbiddenPhraseCommand>
{
    public AddForbiddenPhraseCommandValidator()
    {
        RuleFor(command => command.Text)
            .Must(ForbiddenPhrase.HasValidText)
            .WithMessage(Errors.ForbiddenPhrase.InvalidText.Description);
    }
}
