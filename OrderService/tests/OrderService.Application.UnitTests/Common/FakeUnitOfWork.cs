using Shared.Application.Persistence;

namespace OrderService.Application.UnitTests.Common;

public sealed class FakeUnitOfWork : IUnitOfWork
{
    public int Saves { get; private set; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        Saves++;

        return Task.FromResult(0);
    }
}
