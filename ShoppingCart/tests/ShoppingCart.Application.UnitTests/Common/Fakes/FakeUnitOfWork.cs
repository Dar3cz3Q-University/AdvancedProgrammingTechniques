using Shared.Application.Persistence;

namespace ShoppingCart.Application.UnitTests.Common.Fakes;

public sealed class FakeUnitOfWork(CallLog log) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        log.Add("save");

        return Task.FromResult(0);
    }
}
