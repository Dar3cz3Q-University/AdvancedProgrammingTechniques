using AdvancedApp.Domain.Common.Models;

namespace AdvancedApp.Domain.ForbiddenPhrases.ValueObjects;

public sealed class ForbiddenPhraseId : ValueObject
{
    private ForbiddenPhraseId(Guid value)
    {
        Value = value;
    }

    public Guid Value { get; private set; }

    public static ForbiddenPhraseId CreateUnique() => new(Guid.CreateVersion7());

    public static ForbiddenPhraseId Create(Guid value) => new(value);

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}
