using AdvancedApp.Domain.ForbiddenPhrases;
using ErrorOr;
using MediatR;

namespace AdvancedApp.Application.ForbiddenPhrases.Command.AddForbiddenPhrase;

public sealed record AddForbiddenPhraseCommand(string Text) : IRequest<ErrorOr<ForbiddenPhrase>>;
