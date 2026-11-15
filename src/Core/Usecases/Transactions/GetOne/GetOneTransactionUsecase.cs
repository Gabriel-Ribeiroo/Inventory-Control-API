namespace Core.Usecases.Transactions.GetOne;

using Core.Domain.Exceptions;
using Core.Out.Repositories;

public sealed class GetOneTransactionUsecase(ITransactionRepository repo)
{

    public async Task<GetOneTransactionResponse> ExecuteAsync(Guid id, CancellationToken ct)
    {
        var details = await repo.GetOneAsync(id, ct)
            ?? throw new NotFoundException("Movimentação não encontrada.");

        return new GetOneTransactionResponse(details.Transaction, details.ProductName, details.Username);
    }

}
