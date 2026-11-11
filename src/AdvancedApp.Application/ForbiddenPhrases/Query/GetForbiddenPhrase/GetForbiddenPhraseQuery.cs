using AdvancedApp.Domain.ForbiddenPhrases;
using ErrorOr;
using MediatR;

namespace AdvancedApp.Application.ForbiddenPhrases.Query.GetForbiddenPhrase;

public sealed record GetForbiddenPhraseQuery(Guid Id) : IRequest<ErrorOr<ForbiddenPhrase>>;
