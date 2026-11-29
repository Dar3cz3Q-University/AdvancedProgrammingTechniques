using ErrorOr;
using MediatR;

namespace ProductService.Application.ForbiddenPhrases.Command.DeleteForbiddenPhrase;

public sealed record DeleteForbiddenPhraseCommand(Guid Id) : IRequest<ErrorOr<Deleted>>;
