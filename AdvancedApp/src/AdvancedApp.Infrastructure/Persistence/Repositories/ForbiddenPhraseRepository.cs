using AdvancedApp.Application.Common.Interfaces.Persistence;
using AdvancedApp.Domain.ForbiddenPhrases;
using AdvancedApp.Domain.ForbiddenPhrases.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace AdvancedApp.Infrastructure.Persistence.Repositories;

internal sealed class ForbiddenPhraseRepository(AppDbContext context) : IForbiddenPhraseRepository
{
    public async Task<IReadOnlyList<ForbiddenPhrase>> ListAsync(CancellationToken cancellationToken) =>
        await context.ForbiddenPhrases.AsNoTracking().OrderBy(phrase => phrase.Text).ToListAsync(cancellationToken);

    public Task<ForbiddenPhrase?> GetByIdAsync(ForbiddenPhraseId id, CancellationToken cancellationToken) =>
        context.ForbiddenPhrases.FirstOrDefaultAsync(phrase => phrase.Id == id, cancellationToken);

    public Task<bool> ExistsAsync(string text, CancellationToken cancellationToken) =>
        context.ForbiddenPhrases.AnyAsync(phrase => phrase.Text == text, cancellationToken);

    public void Add(ForbiddenPhrase phrase) => context.ForbiddenPhrases.Add(phrase);

    public void Remove(ForbiddenPhrase phrase) => context.ForbiddenPhrases.Remove(phrase);
}
