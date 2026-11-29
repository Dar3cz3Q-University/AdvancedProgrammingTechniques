using ProductService.Domain.ForbiddenPhrases;
using ErrorOr;
using MediatR;

namespace ProductService.Application.ForbiddenPhrases.Command.AddForbiddenPhrase;

public sealed record AddForbiddenPhraseCommand(string Text) : IRequest<ErrorOr<ForbiddenPhrase>>;
