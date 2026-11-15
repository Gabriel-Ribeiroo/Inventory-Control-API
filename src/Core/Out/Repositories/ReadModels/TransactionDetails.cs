namespace Core.Out.Repositories.ReadModels;

using Core.Domain.Transaction;

public sealed record TransactionDetails(Transaction Transaction, string ProductName, string Username); 