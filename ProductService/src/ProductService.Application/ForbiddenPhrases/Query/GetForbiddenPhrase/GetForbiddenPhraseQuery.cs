using ProductService.Domain.ForbiddenPhrases;
using ErrorOr;
using MediatR;

namespace ProductService.Application.ForbiddenPhrases.Query.GetForbiddenPhrase;

public sealed record GetForbiddenPhraseQuery(Guid Id) : IRequest<ErrorOr<ForbiddenPhrase>>;
