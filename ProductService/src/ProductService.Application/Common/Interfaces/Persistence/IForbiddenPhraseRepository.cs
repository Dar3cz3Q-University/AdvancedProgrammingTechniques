using ProductService.Domain.ForbiddenPhrases;
using ProductService.Domain.ForbiddenPhrases.ValueObjects;

namespace ProductService.Application.Common.Interfaces.Persistence;

public interface IForbiddenPhraseRepository
{
    Task<IReadOnlyList<ForbiddenPhrase>> ListAsync(CancellationToken cancellationToken);

    Task<ForbiddenPhrase?> GetByIdAsync(ForbiddenPhraseId id, CancellationToken cancellationToken);

    Task<bool> ExistsAsync(string text, CancellationToken cancellationToken);

    void Add(ForbiddenPhrase phrase);

    void Remove(ForbiddenPhrase phrase);
}
