using AdvancedApp.Application.Common.Interfaces.Persistence;
using AdvancedApp.Domain.Common.Errors;
using AdvancedApp.Domain.ForbiddenPhrases;
using AdvancedApp.Domain.ForbiddenPhrases.ValueObjects;
using ErrorOr;
using MediatR;

namespace AdvancedApp.Application.ForbiddenPhrases.Query.GetForbiddenPhrase;

public sealed class GetForbiddenPhraseQueryHandler(IForbiddenPhraseRepository phrases)
    : IRequestHandler<GetForbiddenPhraseQuery, ErrorOr<ForbiddenPhrase>>
{
    public async Task<ErrorOr<ForbiddenPhrase>> Handle(GetForbiddenPhraseQuery request, CancellationToken cancellationToken)
    {
        var phrase = await phrases.GetByIdAsync(ForbiddenPhraseId.Create(request.Id), cancellationToken);

        return phrase is null ? Errors.ForbiddenPhrase.NotFound : phrase;
    }
}
