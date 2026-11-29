using ProductService.Domain.ForbiddenPhrases;
using MediatR;

namespace ProductService.Application.ForbiddenPhrases.Query.ListForbiddenPhrases;

public sealed record ListForbiddenPhrasesQuery : IRequest<IReadOnlyList<ForbiddenPhrase>>;
