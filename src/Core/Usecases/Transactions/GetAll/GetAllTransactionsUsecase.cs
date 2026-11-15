namespace Core.Usecases.Transactions.GetAll;

using Core.Out.Repositories;

public sealed class GetAllTransactionsUsecase(ITransactionRepository repo)
{

    public async Task<GetAllTransactionsResponse> ExecuteAsync(CancellationToken ct)
    {
        var transactions = await repo.GetAllAsync(ct);

        return new GetAllTransactionsResponse(transactions);
    }

}
