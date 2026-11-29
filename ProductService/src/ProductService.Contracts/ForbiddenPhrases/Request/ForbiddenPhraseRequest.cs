using System.ComponentModel.DataAnnotations;

namespace ProductService.Contracts.ForbiddenPhrases.Request;

public sealed record ForbiddenPhraseRequest(
    [Required] string Text);
