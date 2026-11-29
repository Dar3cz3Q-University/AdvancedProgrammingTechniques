using ErrorOr;
using MediatR;
using ProductService.Domain.ForbiddenPhrases;

namespace ProductService.Application.ForbiddenPhrases.Query.GetForbiddenPhrase;

public sealed record GetForbiddenPhraseQuery(Guid Id) : IRequest<ErrorOr<ForbiddenPhrase>>;
