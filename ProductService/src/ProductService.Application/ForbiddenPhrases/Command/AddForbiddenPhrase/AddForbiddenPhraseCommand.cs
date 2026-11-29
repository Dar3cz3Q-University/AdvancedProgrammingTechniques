using ErrorOr;
using MediatR;
using ProductService.Domain.ForbiddenPhrases;

namespace ProductService.Application.ForbiddenPhrases.Command.AddForbiddenPhrase;

public sealed record AddForbiddenPhraseCommand(string Text) : IRequest<ErrorOr<ForbiddenPhrase>>;
