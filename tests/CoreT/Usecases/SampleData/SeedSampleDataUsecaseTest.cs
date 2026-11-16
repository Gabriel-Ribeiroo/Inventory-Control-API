namespace CoreT.Usecases.SampleData;

using Core.Domain.Transaction;
using Core.Domain.User;
using Core.Usecases.SampleData;
using CoreT.Usecases.Categories;
using CoreT.Usecases.Products;
using CoreT.Usecases.Transactions;
using CoreT.Usecases.Users;

public class SeedSampleDataUsecaseTest
{

    private readonly FakeCategoryRepository categoriesRepo = new();
    private readonly FakeProductRepository productsRepo = new();
    private readonly FakeTransactionRepository transactionsRepo = new();
    private readonly FakeUserRepository usersRepo = new();
    private readonly FakeUnitOfWork uow = new();
    private readonly SeedSampleDataUsecase sut;

    private readonly User admin = AUser().AsAdmin();

    public SeedSampleDataUsecaseTest()
    {
        usersRepo.WithItems(admin);
        sut = new(categoriesRepo, productsRepo, transactionsRepo, usersRepo, uow);
    }

    [Fact]
    public async Task ExecuteAsync_EmptyDatabase_CreatesCategoriesProductsAndTransactions()
    {
        await sut.ExecuteAsync(new SeedSampleDataCommand(admin.Email), CancellationToken.None);

        Assert.NotEmpty(categoriesRepo.Items);
        Assert.NotEmpty(productsRepo.Items);
        Assert.NotEmpty(transactionsRepo.RegisteredCreates);
        Assert.Equal(1, uow.CommitCount);
    }

    [Fact]
    public async Task ExecuteAsync_EmptyDatabase_EveryProductBelongsToASeededCategory()
    {
        await sut.ExecuteAsync(new SeedSampleDataCommand(admin.Email), CancellationToken.None);

        var categoryIds = categoriesRepo.Items.Select(c => c.Id).ToHashSet();

        Assert.All(productsRepo.Items, p => Assert.Contains(p.CategoryId, categoryIds));
    }

    [Fact]
    public async Task ExecuteAsync_EmptyDatabase_StockMatchesTransactions()
    {
        await sut.ExecuteAsync(new SeedSampleDataCommand(admin.Email), CancellationToken.None);

        Assert.All(productsRepo.Items, product =>
        {
            var movements = transactionsRepo.RegisteredCreates.Where(t => t.ProductId == product.Id);
            var expected = movements.Sum(t => t.Type == TransactionType.Input ? t.Quantity : -t.Quantity);

            Assert.Equal(expected, product.CurrentStock);
        });
    }

    [Fact]
    public async Task ExecuteAsync_EmptyDatabase_TransactionsAreRecordedByAdmin()
    {
        await sut.ExecuteAsync(new SeedSampleDataCommand(admin.Email), CancellationToken.None);

        Assert.All(transactionsRepo.RegisteredCreates, t => Assert.Equal(admin.Id, t.UserId));
    }

    [Fact]
    public async Task ExecuteAsync_EmptyDatabase_HasProductsBelowMinimumStock()
    {
        await sut.ExecuteAsync(new SeedSampleDataCommand(admin.Email), CancellationToken.None);

        Assert.Contains(productsRepo.Items, p => p.CurrentStock < p.MinimumStock);
    }

    [Fact]
    public async Task ExecuteAsync_CategoriesAlreadyExist_DoesNothing()
    {
        categoriesRepo.WithItems(ACategory());

        await sut.ExecuteAsync(new SeedSampleDataCommand(admin.Email), CancellationToken.None);

        Assert.Single(categoriesRepo.Items);
        Assert.Empty(productsRepo.Items);
        Assert.Empty(transactionsRepo.RegisteredCreates);
        Assert.Equal(0, uow.CommitCount);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task ExecuteAsync_MissingAdminEmail_ThrowsInvalidOperation(string? email)
    {
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => sut.ExecuteAsync(new SeedSampleDataCommand(email), CancellationToken.None));
    }

    [Fact]
    public async Task ExecuteAsync_AdminNotFound_ThrowsInvalidOperationWithoutCreatingData()
    {
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => sut.ExecuteAsync(new SeedSampleDataCommand("missing@email.com"), CancellationToken.None));

        Assert.Empty(categoriesRepo.Items);
        Assert.Equal(0, uow.CommitCount);
    }

    [Fact]
    public async Task ExecuteAsync_RepassCancellationTokenToRepositoriesAndUnitOfWork()
    {
        using var cts = new CancellationTokenSource();

        await sut.ExecuteAsync(new SeedSampleDataCommand(admin.Email), cts.Token);

        Assert.All(categoriesRepo.ReceivedTokens, token => Assert.Equal(cts.Token, token));
        Assert.All(productsRepo.ReceivedTokens, token => Assert.Equal(cts.Token, token));
        Assert.All(usersRepo.ReceivedTokens, token => Assert.Equal(cts.Token, token));
        Assert.Equal(cts.Token, Assert.Single(uow.ReceivedTokens));
    }

}
