using ProductService.Application.Common.Interfaces.Persistence;
using ProductService.Domain.Common.Errors;
using ProductService.Domain.ForbiddenPhrases;
using ProductService.Domain.ForbiddenPhrases.ValueObjects;
using ErrorOr;
using MediatR;

namespace ProductService.Application.ForbiddenPhrases.Query.GetForbiddenPhrase;

public sealed class GetForbiddenPhraseQueryHandler(IForbiddenPhraseRepository phrases)
    : IRequestHandler<GetForbiddenPhraseQuery, ErrorOr<ForbiddenPhrase>>
{
    public async Task<ErrorOr<ForbiddenPhrase>> Handle(GetForbiddenPhraseQuery request, CancellationToken cancellationToken)
    {
        var phrase = await phrases.GetByIdAsync(ForbiddenPhraseId.Create(request.Id), cancellationToken);

        return phrase is null ? Errors.ForbiddenPhrase.NotFound : phrase;
    }
}
