using ErrorOr;
using MediatR;

namespace AdvancedApp.Application.ForbiddenPhrases.Command.DeleteForbiddenPhrase;

public sealed record DeleteForbiddenPhraseCommand(Guid Id) : IRequest<ErrorOr<Deleted>>;
