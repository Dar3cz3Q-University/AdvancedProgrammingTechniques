using AdvancedApp.Domain.ForbiddenPhrases;
using MediatR;

namespace AdvancedApp.Application.ForbiddenPhrases.Query.ListForbiddenPhrases;

public sealed record ListForbiddenPhrasesQuery : IRequest<IReadOnlyList<ForbiddenPhrase>>;
