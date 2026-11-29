using ErrorOr;
using ProductService.Domain.Common.Errors;
using ProductService.Domain.ForbiddenPhrases.ValueObjects;
using ProductService.Domain.Products;
using Shared.Domain.Models;

namespace ProductService.Domain.ForbiddenPhrases;

public sealed class ForbiddenPhrase : Entity<ForbiddenPhraseId>
{
    private ForbiddenPhrase(ForbiddenPhraseId id, string text)
        : base(id)
    {
        Text = text;
    }

    public string Text { get; private set; }

    public static bool HasValidText(string text) =>
        text.Length is > 0 and <= ProductRules.MaxNameLength && text.All(char.IsLetterOrDigit);

    public static ErrorOr<ForbiddenPhrase> Create(string text)
    {
        if (!HasValidText(text))
        {
            return Errors.ForbiddenPhrase.InvalidText;
        }

        return new ForbiddenPhrase(ForbiddenPhraseId.CreateUnique(), text);
    }

    public bool IsContainedIn(string name) => name.Contains(Text, StringComparison.OrdinalIgnoreCase);
}
