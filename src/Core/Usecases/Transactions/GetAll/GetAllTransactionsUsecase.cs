namespace Core.Usecases.Transactions.GetAll;

using Core.Domain.Exceptions;
using Core.Out.Repositories;

public sealed class GetAllTransactionsUsecase(ITransactionRepository repo)
{

    public async Task<GetAllTransactionsResponse> ExecuteAsync(GetAllTransactionsQuery query, CancellationToken ct)
    {
        if (query.Type.HasValue && !Enum.IsDefined(query.Type.Value))
            throw new ValidationException(errors: ["O tipo da movimentação deve ser entrada ou saída."]);

        var transactions = await repo.GetAllAsync(query.Type, ct);

        return new GetAllTransactionsResponse(transactions);
    }

}
