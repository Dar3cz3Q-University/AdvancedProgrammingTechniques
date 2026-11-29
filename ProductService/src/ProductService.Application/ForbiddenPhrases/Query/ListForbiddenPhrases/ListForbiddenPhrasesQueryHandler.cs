using MediatR;
using ProductService.Application.Common.Interfaces.Persistence;
using ProductService.Domain.ForbiddenPhrases;

namespace ProductService.Application.ForbiddenPhrases.Query.ListForbiddenPhrases;

public sealed class ListForbiddenPhrasesQueryHandler(IForbiddenPhraseRepository phrases)
    : IRequestHandler<ListForbiddenPhrasesQuery, IReadOnlyList<ForbiddenPhrase>>
{
    public Task<IReadOnlyList<ForbiddenPhrase>> Handle(
        ListForbiddenPhrasesQuery request,
        CancellationToken cancellationToken) =>
        phrases.ListAsync(cancellationToken);
}
