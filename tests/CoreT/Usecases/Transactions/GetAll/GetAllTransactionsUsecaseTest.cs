namespace CoreT.Usecases.Transactions.GetAll;

using Core.Domain.Exceptions;
using Core.Domain.Transaction;
using Core.Out.Repositories.ReadModels;
using Core.Usecases.Transactions.GetAll;

public class GetAllTransactionsUsecaseTest
{

    private readonly FakeTransactionRepository repo = new();
    private readonly GetAllTransactionsUsecase sut;

    private readonly GetAllTransactionsQuery nullQuery = new(null);

    public GetAllTransactionsUsecaseTest()
    {
        sut = new GetAllTransactionsUsecase(repo);
    }

    [Fact]
    public async Task ExecuteAsync_WhenNoTransaction_ReturnsEmptyArray()
    {
        var response = await sut.ExecuteAsync(nullQuery, CancellationToken.None);

        Assert.Empty(response.Transactions);
    }

    [Fact]
    public async Task ExecuteAsync_WhenThereAreTransactions_ReturnsResponseWithTransactions()
    {
        var first = new TransactionDetails(ATransaction(), "Prego", "Maria");
        var second = new TransactionDetails(ATransaction().AsOutput(), "Parafuso", "João");

        repo.WithItems(first, second);

        var response = await sut.ExecuteAsync(nullQuery, CancellationToken.None);

        Assert.Equal([first, second], response.Transactions);
    }

    [Fact]
    public async Task ExecuteAsync_WhenTypeInput_ReturnsOnlyInputTransactions()
    {
        var first = new TransactionDetails(ATransaction().AsInput(), "Prego", "Maria");
        var second = new TransactionDetails(ATransaction().AsOutput(), "Parafuso", "João");
        var third = new TransactionDetails(ATransaction().AsInput(), "Martelo", "Ana");

        repo.WithItems(first, second, third);

        var response = await sut.ExecuteAsync(new GetAllTransactionsQuery(TransactionType.Input), CancellationToken.None);

        Assert.Equal([first, third], response.Transactions);
    }

    [Fact]
    public async Task ExecuteAsync_WhenTypeOutput_ReturnsOnlyOutputTransactions()
    {
        var first = new TransactionDetails(ATransaction().AsOutput(), "Prego", "Maria");
        var second = new TransactionDetails(ATransaction().AsInput(), "Parafuso", "João");
        var third = new TransactionDetails(ATransaction().AsOutput(), "Martelo", "Ana");

        repo.WithItems(first, second, third);

        var response = await sut.ExecuteAsync(new GetAllTransactionsQuery(TransactionType.Output), CancellationToken.None);

        Assert.Equal([first, third], response.Transactions);
    }

    [Fact]
    public async Task ExecuteAsync_WhenTypeNotDefined_ThrowsValidationException()
    {
        var query = new GetAllTransactionsQuery((TransactionType)99);

        await Assert.ThrowsAsync<ValidationException>(() => sut.ExecuteAsync(query, CancellationToken.None));
        Assert.Empty(repo.ReceivedTokens);
    }

    [Fact]
    public async Task ExecuteAsync_RepassCancellationTokenToRepo()
    {
        using var cts = new CancellationTokenSource();

        await sut.ExecuteAsync(nullQuery, cts.Token);

        Assert.Single(repo.ReceivedTokens);
        Assert.Equal(cts.Token, repo.ReceivedTokens[0]);
    }

}
