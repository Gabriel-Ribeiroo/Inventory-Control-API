namespace Core.Usecases.Transactions.GetOne;

using Core.Domain.Transaction;

public sealed record GetOneTransactionResponse(Transaction Transaction, string ProductName, string Username);
