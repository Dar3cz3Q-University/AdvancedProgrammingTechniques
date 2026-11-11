using AdvancedApp.Application.Common.Interfaces.Persistence;
using AdvancedApp.Domain.ForbiddenPhrases;
using MediatR;

namespace AdvancedApp.Application.ForbiddenPhrases.Query.ListForbiddenPhrases;

public sealed class ListForbiddenPhrasesQueryHandler(IForbiddenPhraseRepository phrases)
    : IRequestHandler<ListForbiddenPhrasesQuery, IReadOnlyList<ForbiddenPhrase>>
{
    public Task<IReadOnlyList<ForbiddenPhrase>> Handle(
        ListForbiddenPhrasesQuery request,
        CancellationToken cancellationToken) =>
        phrases.ListAsync(cancellationToken);
}
