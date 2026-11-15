using Core.Domain.Transaction;
using Core.Out.Repositories;
using Core.Out.Repositories.ReadModels;

namespace CoreT.Usecases.Transactions;

public sealed class FakeTransactionRepository : ITransactionRepository
{

    public List<TransactionDetails> Items { get; } = [];
    public List<Transaction> RegisteredCreates { get; } = [];
    public List<CancellationToken> ReceivedTokens { get; private set; } = [];

    public Task<List<TransactionDetails>> GetAllAsync(CancellationToken ct)
    {
        BeforeEach(ct);

        return Task.FromResult(Items.ToList());
    }

    public Task<TransactionDetails?> GetOneAsync(Guid id, CancellationToken ct)
    {
        BeforeEach(ct);
        var details = Items.FirstOrDefault(i => i.Transaction.Id == id);

        return Task.FromResult(details);
    }

    public void RegisterCreate(Transaction transaction)
    {
        RegisteredCreates.Add(transaction);
    }

    private void BeforeEach(CancellationToken ct)
    {
        ReceivedTokens.Add(ct);
    }

    public void WithItems(params TransactionDetails[] items)
    {
        Items.AddRange(items);
    }

}
