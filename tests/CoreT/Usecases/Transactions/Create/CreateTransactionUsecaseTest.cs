using Core.Domain.Exceptions;
using Core.Domain.Product;
using Core.Domain.Transaction;
using Core.Usecases.Transactions.Create;
using CoreT.Usecases.Products;

namespace CoreT.Usecases.Transactions.Create;

public class CreateTransactionUsecaseTest
{

    private readonly FakeProductRepository productsRepo = new();
    private readonly FakeTransactionRepository transactionsRepo = new();
    private readonly FakeUnitOfWork uow = new();
    private readonly CreateTransactionUsecase sut;

    private static readonly Guid UserId = Guid.CreateVersion7();
    private const string Username = "User";

    public CreateTransactionUsecaseTest()
    {
        sut = new CreateTransactionUsecase(productsRepo, transactionsRepo, uow);
    }

    private static CreateTransactionCommand CommandFor(Guid productId, TransactionType type = TransactionType.Input, int quantity = 3, string? description = "Description")
        => new(productId, UserId, Username, type, quantity, description);

    [Fact]
    public async Task ExecuteAsync_Input_AddsStockToProduct()
    {
        Product product = AProduct().WithStock(10);
        productsRepo.WithItems(product);

        await sut.ExecuteAsync(CommandFor(product.Id, TransactionType.Input, 3), CancellationToken.None);

        Assert.Equal(13, product.CurrentStock);
    }

    [Fact]
    public async Task ExecuteAsync_Output_RemovesStockFromProduct()
    {
        Product product = AProduct().WithStock(10);
        productsRepo.WithItems(product);

        await sut.ExecuteAsync(CommandFor(product.Id, TransactionType.Output, 3), CancellationToken.None);

        Assert.Equal(7, product.CurrentStock);
    }

    [Fact]
    public async Task ExecuteAsync_OutputOfEntireStock_LeavesProductWithZeroStock()
    {
        Product product = AProduct().WithStock(5);
        productsRepo.WithItems(product);

        await sut.ExecuteAsync(CommandFor(product.Id, TransactionType.Output, 5), CancellationToken.None);

        Assert.Equal(0, product.CurrentStock);
    }

    [Fact]
    public async Task ExecuteAsync_ValidCommand_RegistersProductUpdate()
    {
        Product product = AProduct().WithStock(10);
        productsRepo.WithItems(product);

        await sut.ExecuteAsync(CommandFor(product.Id), CancellationToken.None);

        var updated = Assert.Single(productsRepo.RegisteredUpdates);
        Assert.Same(product, updated);
    }

    [Fact]
    public async Task ExecuteAsync_ValidCommand_RegistersTransactionWithCommandData()
    {
        Product product = AProduct().WithStock(10);
        productsRepo.WithItems(product);

        var command = CommandFor(product.Id, TransactionType.Output, 4, "Venda");

        await sut.ExecuteAsync(command, CancellationToken.None);

        var transaction = Assert.Single(transactionsRepo.RegisteredCreates);

        Assert.Equal(product.Id, transaction.ProductId);
        Assert.Equal(command.UserId, transaction.UserId);
        Assert.Equal(command.Type, transaction.Type);
        Assert.Equal(command.Quantity, transaction.Quantity);
        Assert.Equal(command.Description, transaction.Description);
    }

    [Fact]
    public async Task ExecuteAsync_ValidCommand_CommitsOnce()
    {
        Product product = AProduct().WithStock(10);
        productsRepo.WithItems(product);

        await sut.ExecuteAsync(CommandFor(product.Id), CancellationToken.None);

        Assert.Equal(1, uow.CommitCount);
    }

    [Fact]
    public async Task ExecuteAsync_ValidCommand_ReturnsResponseWithTransactionProductNameAndUsername()
    {
        Product product = AProduct().WithName("Parafuso").WithStock(10);
        productsRepo.WithItems(product);

        var response = await sut.ExecuteAsync(CommandFor(product.Id), CancellationToken.None);

        var transaction = Assert.Single(transactionsRepo.RegisteredCreates);

        Assert.Same(transaction, response.Transaction);
        Assert.Equal("Parafuso", response.ProductName);
        Assert.Equal(Username, response.Username);
    }

    [Fact]
    public async Task ExecuteAsync_ProductNotFound_ThrowsNotFoundException()
    {
        Product product = AProduct();

        await Assert.ThrowsAsync<NotFoundException>(() => sut.ExecuteAsync(CommandFor(product.Id), CancellationToken.None));
    }

    [Fact]
    public async Task ExecuteAsync_InsufficientStock_ThrowsConflictException()
    {
        Product product = AProduct().WithStock(2);
        productsRepo.WithItems(product);

        await Assert.ThrowsAsync<ConflictException>(() =>
            sut.ExecuteAsync(CommandFor(product.Id, TransactionType.Output, 5), CancellationToken.None));
    }

    [Fact]
    public async Task ExecuteAsync_InactiveProduct_ThrowsConflictExceptionAndDoesNotCommit()
    {
        Product product = AProduct().WithStock(10).Inactive();
        productsRepo.WithItems(product);

        await Assert.ThrowsAsync<ConflictException>(() => sut.ExecuteAsync(CommandFor(product.Id), CancellationToken.None));

        Assert.Equal(10, product.CurrentStock);
        Assert.Empty(transactionsRepo.RegisteredCreates);
        Assert.Equal(0, uow.CommitCount);
    }

    [Fact]
    public async Task ExecuteAsync_RepassCancellationTokenToRepoAndUnitOfWork()
    {
        Product product = AProduct().WithStock(10);
        productsRepo.WithItems(product);

        using var cts = new CancellationTokenSource();

        await sut.ExecuteAsync(CommandFor(product.Id), cts.Token);

        Assert.Single(productsRepo.ReceivedTokens);
        Assert.Equal(cts.Token, productsRepo.ReceivedTokens[0]);

        Assert.Single(uow.ReceivedTokens);
        Assert.Equal(cts.Token, uow.ReceivedTokens[0]);
    }

}