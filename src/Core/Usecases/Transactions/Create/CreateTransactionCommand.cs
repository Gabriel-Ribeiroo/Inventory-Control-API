namespace Core.Usecases.Transactions.Create;

using Core.Domain.Transaction;

public sealed record CreateTransactionCommand(Guid ProductId, Guid UserId, string Username, TransactionType Type, int Quantity, string? Description); 