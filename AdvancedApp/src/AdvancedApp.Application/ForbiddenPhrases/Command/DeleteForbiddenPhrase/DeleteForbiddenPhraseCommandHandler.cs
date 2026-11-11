using AdvancedApp.Application.Common.Interfaces.Persistence;
using AdvancedApp.Domain.Common.Errors;
using AdvancedApp.Domain.ForbiddenPhrases.ValueObjects;
using ErrorOr;
using MediatR;
using Shared.Application.Persistence;

namespace AdvancedApp.Application.ForbiddenPhrases.Command.DeleteForbiddenPhrase;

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
