namespace Core.Usecases.Transactions.GetAll;

using Core.Out.Repositories.ReadModels;

public sealed record GetAllTransactionsResponse(List<TransactionDetails> Transactions);
