namespace Core.Usecases.Transactions.GetAll;

using Core.Domain.Transaction;

public sealed record GetAllTransactionsQuery(TransactionType? Type);