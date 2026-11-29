using ErrorOr;
using MediatR;
using ProductService.Application.Common.Interfaces.Persistence;
using ProductService.Domain.Common.Errors;
using ProductService.Domain.ForbiddenPhrases;
using Shared.Application.Exceptions;
using Shared.Application.Persistence;

namespace ProductService.Application.ForbiddenPhrases.Command.AddForbiddenPhrase;

public sealed class AddForbiddenPhraseCommandHandler(IForbiddenPhraseRepository phrases, IUnitOfWork unitOfWork)
    : IRequestHandler<AddForbiddenPhraseCommand, ErrorOr<ForbiddenPhrase>>
{
    public async Task<ErrorOr<ForbiddenPhrase>> Handle(
        AddForbiddenPhraseCommand request,
        CancellationToken cancellationToken)
    {
        var phrase = ForbiddenPhrase.Create(request.Text);

        if (phrase.IsError)
        {
            return phrase.Errors;
        }

        if (await phrases.ExistsAsync(request.Text, cancellationToken))
        {
            return Errors.ForbiddenPhrase.AlreadyExists(request.Text);
        }

        phrases.Add(phrase.Value);

        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (UniqueConstraintViolationException)
        {
            return Errors.ForbiddenPhrase.AlreadyExists(request.Text);
        }

        return phrase;
    }
}
