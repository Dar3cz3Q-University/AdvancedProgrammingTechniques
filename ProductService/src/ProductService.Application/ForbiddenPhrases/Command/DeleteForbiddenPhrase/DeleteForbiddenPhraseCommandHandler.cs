using ErrorOr;
using MediatR;
using ProductService.Application.Common.Interfaces.Persistence;
using ProductService.Domain.Common.Errors;
using ProductService.Domain.ForbiddenPhrases.ValueObjects;
using Shared.Application.Persistence;

namespace ProductService.Application.ForbiddenPhrases.Command.DeleteForbiddenPhrase;

public sealed class DeleteForbiddenPhraseCommandHandler(IForbiddenPhraseRepository phrases, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteForbiddenPhraseCommand, ErrorOr<Deleted>>
{
    public async Task<ErrorOr<Deleted>> Handle(DeleteForbiddenPhraseCommand request, CancellationToken cancellationToken)
    {
        var phrase = await phrases.GetByIdAsync(ForbiddenPhraseId.Create(request.Id), cancellationToken);

        if (phrase is null)
        {
            return Errors.ForbiddenPhrase.NotFound;
        }

        phrases.Remove(phrase);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Deleted;
    }
}
