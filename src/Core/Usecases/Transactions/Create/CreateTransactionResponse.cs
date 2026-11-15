namespace Core.Usecases.Transactions.Create;

using Core.Domain.Transaction;

public sealed record CreateTransactionResponse(Transaction Transaction, string ProductName, string Username); 