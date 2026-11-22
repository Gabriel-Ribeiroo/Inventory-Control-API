namespace Core.Out.Repositories;

using Core.Domain.Transaction;
using Core.Out.Repositories.ReadModels;

public interface ITransactionRepository
{
    Task<List<TransactionDetails>> GetAllAsync(TransactionType? type, CancellationToken ct);
    Task<TransactionDetails?> GetOneAsync(Guid id, CancellationToken ct);
    void RegisterCreate(Transaction transaction);
}
