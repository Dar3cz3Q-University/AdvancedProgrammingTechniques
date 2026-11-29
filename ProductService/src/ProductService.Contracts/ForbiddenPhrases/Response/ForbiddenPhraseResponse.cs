namespace ProductService.Contracts.ForbiddenPhrases.Response;

public sealed record ForbiddenPhraseResponse(
    Guid Id,
    string Text);
