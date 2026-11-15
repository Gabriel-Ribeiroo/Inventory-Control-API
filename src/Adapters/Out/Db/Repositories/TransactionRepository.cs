using Core.Domain.Transaction;
using Core.Out.Repositories;
using Core.Out.Repositories.ReadModels;
using Microsoft.EntityFrameworkCore;

namespace Adapters.Out.Db.Repositories;

public sealed class TransactionRepository(AppDbContext db) : ITransactionRepository
{

    public async Task<List<TransactionDetails>> GetAllAsync(CancellationToken ct)
    {
        return await (
            from t in db.Transactions.AsNoTracking()
            join p in db.Products on t.ProductId equals p.Id
            join u in db.Users on t.UserId equals u.Id
            orderby t.CreatedAt descending
            select new TransactionDetails(t, p.Name, u.Name)
        ).ToListAsync(ct);
    }

    public async Task<TransactionDetails?> GetOneAsync(Guid id, CancellationToken ct)
    {
        return await (
            from t in db.Transactions.AsNoTracking()
            join p in db.Products on t.ProductId equals p.Id
            join u in db.Users on t.UserId equals u.Id
            where t.Id == id
            select new TransactionDetails(t, p.Name, u.Name)
        ).FirstOrDefaultAsync(ct);
    }

    public void RegisterCreate(Transaction transaction)
    {
        db.Transactions.Add(transaction);
    }

}
