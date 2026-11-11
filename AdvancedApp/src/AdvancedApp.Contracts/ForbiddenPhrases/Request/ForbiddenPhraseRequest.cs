using System.ComponentModel.DataAnnotations;

namespace AdvancedApp.Contracts.ForbiddenPhrases.Request;

public sealed record ForbiddenPhraseRequest(
    [Required] string Text);
