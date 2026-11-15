using Core.Out;

namespace CoreT.Usecases;

public sealed class FakeUnitOfWork : IUnitOfWork
{

    public int CommitCount { get; private set; }
    public List<CancellationToken> ReceivedTokens { get; } = [];

    public Task CommitAsync(CancellationToken ct)
    {
        ReceivedTokens.Add(ct);
        CommitCount++;

        return Task.CompletedTask;
    }

}
