using MediatR;
using ProductService.Domain.ForbiddenPhrases;

namespace ProductService.Application.ForbiddenPhrases.Query.ListForbiddenPhrases;

public sealed record ListForbiddenPhrasesQuery : IRequest<IReadOnlyList<ForbiddenPhrase>>;
