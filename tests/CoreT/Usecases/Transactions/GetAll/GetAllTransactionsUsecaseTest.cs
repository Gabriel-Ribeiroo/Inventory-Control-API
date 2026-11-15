namespace CoreT.Usecases.Transactions.GetAll;

using Core.Out.Repositories.ReadModels;
using Core.Usecases.Transactions.GetAll;

public class GetAllTransactionsUsecaseTest
{

    private readonly FakeTransactionRepository repo = new();
    private readonly GetAllTransactionsUsecase sut;

    public GetAllTransactionsUsecaseTest()
    {
        sut = new GetAllTransactionsUsecase(repo);
    }

    [Fact]
    public async Task ExecuteAsync_WhenNoTransaction_ReturnsEmptyArray()
    {
        var response = await sut.ExecuteAsync(CancellationToken.None);

        Assert.Empty(response.Transactions);
    }

    [Fact]
    public async Task ExecuteAsync_WhenThereAreTransactions_ReturnsResponseWithTransactions()
    {
        var first = new TransactionDetails(ATransaction(), "Prego", "Maria");
        var second = new TransactionDetails(ATransaction().AsOutput(), "Parafuso", "João");

        repo.WithItems(first, second);

        var response = await sut.ExecuteAsync(CancellationToken.None);

        Assert.Equal([first, second], response.Transactions);
    }

    [Fact]
    public async Task ExecuteAsync_RepassCancellationTokenToRepo()
    {
        using var cts = new CancellationTokenSource();

        await sut.ExecuteAsync(cts.Token);

        Assert.Single(repo.ReceivedTokens);
        Assert.Equal(cts.Token, repo.ReceivedTokens[0]);
    }

}
