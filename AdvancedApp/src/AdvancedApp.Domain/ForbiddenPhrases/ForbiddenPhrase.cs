using AdvancedApp.Domain.Common.Errors;
using AdvancedApp.Domain.Common.Models;
using AdvancedApp.Domain.ForbiddenPhrases.ValueObjects;
using AdvancedApp.Domain.Products;
using ErrorOr;

namespace AdvancedApp.Domain.ForbiddenPhrases;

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
