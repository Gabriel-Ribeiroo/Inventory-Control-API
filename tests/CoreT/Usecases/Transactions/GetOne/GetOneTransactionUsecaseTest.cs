namespace CoreT.Usecases.Transactions.GetOne;

using Core.Domain.Exceptions;
using Core.Domain.Transaction;
using Core.Out.Repositories.ReadModels;
using Core.Usecases.Transactions.GetOne;

public class GetOneTransactionUsecaseTest
{
    private readonly FakeTransactionRepository repo = new();
    private readonly GetOneTransactionUsecase sut;

    public GetOneTransactionUsecaseTest()
    {
        sut = new GetOneTransactionUsecase(repo);
    }

    [Fact]
    public async Task ExecuteAsync_TransactionFound_ReturnsResponseWithTransactionProductNameAndUsername()
    {
        Transaction first = ATransaction();
        Transaction second = ATransaction().AsOutput();
        repo.WithItems(
            new TransactionDetails(first, "Prego", "Maria"),
            new TransactionDetails(second, "Parafuso", "João")
        );

        var response = await sut.ExecuteAsync(second.Id, CancellationToken.None);

        Assert.Same(second, response.Transaction);
        Assert.Equal("Parafuso", response.ProductName);
        Assert.Equal("João", response.Username);
    }

    [Fact]
    public async Task ExecuteAsync_TransactionNotFound_Throws_NotFoundException()
    {
        var id = Guid.Empty;

        await Assert.ThrowsAsync<NotFoundException>(() => sut.ExecuteAsync(id, CancellationToken.None));
    }

    [Fact]
    public async Task ExecuteAsync_RepassCancellationTokenToRepo()
    {
        Transaction transaction = ATransaction();
        repo.WithItems(new TransactionDetails(transaction, "Product", "User"));

        using var cts = new CancellationTokenSource();

        await sut.ExecuteAsync(transaction.Id, cts.Token);

        Assert.Single(repo.ReceivedTokens);
        Assert.Equal(cts.Token, repo.ReceivedTokens[0]);
    }

}
