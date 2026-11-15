namespace Core.Usecases.Transactions.Create;

using Core.Domain.Exceptions;
using Core.Domain.Transaction;
using Core.Out;
using Core.Out.Repositories;

public sealed class CreateTransactionUsecase(IProductRepository productsRepo, ITransactionRepository transactionsRepo, IUnitOfWork uow)
{

    public async Task<CreateTransactionResponse> ExecuteAsync(CreateTransactionCommand command, CancellationToken ct)
    {
        var product = await productsRepo.GetOneAsync(command.ProductId, ct) ?? 
            throw new NotFoundException("Produto não encontrado.");

        if (!product.IsActive)
            throw new ConflictException("Não é possível movimentar o estoque de um produto inativo.");

        var transaction = Transaction.Create(product.Id, command.UserId, command.Type, command.Quantity, command.Description); 
        
        switch (transaction.Type)
        {
            case TransactionType.Input: product.AddStock(transaction.Quantity); break;
            case TransactionType.Output: product.RemoveStock(transaction.Quantity); break; 
        }

        productsRepo.RegisterUpdate(product);
        transactionsRepo.RegisterCreate(transaction);

        await uow.CommitAsync(ct);

        return new CreateTransactionResponse(transaction, product.Name, command.Username);
    }

}