namespace CoreT.Usecases.Products.GetAll;

using Core.Domain.Product;
using Core.Usecases.Products.GetAll;

public class GetAllProductsUsecaseTest
{

    private readonly FakeProductRepository repo = new();
    private readonly GetAllProductsUsecase sut; 

    private readonly GetAllProductsQuery nullQuery = new(null, null, null);

    public GetAllProductsUsecaseTest()
    {
        sut = new GetAllProductsUsecase(repo); 
    }

  
    [Fact]
    public async Task ExecuteAsync_WhenNoProduct_ReturnsEmptyArray()
    {
        var response = await sut.ExecuteAsync(nullQuery, CancellationToken.None);

        Assert.Empty(response.Products); 
    }

    [Fact]
    public async Task ExecuteAsync_WhenThereAreProducts_ReturnsResponseWithProducts()
    {
        Product first = AProduct();
        Product second = AProduct().Inactive();

        repo.WithItems(first, second);

        var response = await sut.ExecuteAsync(nullQuery, CancellationToken.None);

        Assert.Equal([first, second], response.Products);
    }

    [Fact]
    public async Task ExecuteAsync_WhenIsActiveTrue_ReturnsOnlyActiveProducts()
    {
        Product first = AProduct();
        Product second = AProduct().Inactive();
        Product third = AProduct();

        repo.WithItems(first, second, third);

        var response = await sut.ExecuteAsync(new GetAllProductsQuery(true, null, null),CancellationToken.None);

        Assert.Equal([first, third], response.Products); 
    }

    [Fact]
    public async Task ExecuteAsync_WhenIsActiveFalse_ReturnsOnlyDeactivatedProducts()
    {
        Product first = AProduct().Inactive();
        Product second = AProduct();
        Product third = AProduct().Inactive();

        repo.WithItems(first, second, third);

        var response = await sut.ExecuteAsync(new GetAllProductsQuery(false, null, null),CancellationToken.None);

        Assert.Equal([first, third], response.Products);
    }

    [Fact]
    public async Task ExecuteAsync_WhenCategoryIdNotNull_ReturnsOnlyProductsOfCategory()
    {
        var categoryId = Guid.CreateVersion7();

        Product first = AProduct().WithCategory(categoryId).Inactive();
        Product second = AProduct();
        Product third = AProduct().WithCategory(categoryId);

        repo.WithItems(first, second, third);

        var response = await sut.ExecuteAsync(new GetAllProductsQuery(null, null, categoryId),CancellationToken.None);

        Assert.Equal([first, third], response.Products);
    }

    [Fact]
    public async Task ExecuteAsync_WhenLowStockTrue_ReturnsOnlyProductsBelowMinimumStock()
    {
        Product low = AProduct().WithMinimumStock(5).WithStock(2);
        Product enough = AProduct().WithMinimumStock(5).WithStock(10);
        Product exactlyMinimum = AProduct().WithMinimumStock(5).WithStock(5);

        repo.WithItems(low, enough, exactlyMinimum);

        var response = await sut.ExecuteAsync(new GetAllProductsQuery(null, true, null), CancellationToken.None);

        Assert.Equal([low], response.Products);
    }

    [Fact]
    public async Task ExecuteAsync_WhenLowStockFalse_ReturnsOnlyProductsAtOrAboveMinimumStock()
    {
        Product low = AProduct().WithMinimumStock(5).WithStock(2);
        Product enough = AProduct().WithMinimumStock(5).WithStock(10);
        Product exactlyMinimum = AProduct().WithMinimumStock(5).WithStock(5);

        repo.WithItems(low, enough, exactlyMinimum);

        var response = await sut.ExecuteAsync(new GetAllProductsQuery(null, false, null), CancellationToken.None);

        Assert.Equal([enough, exactlyMinimum], response.Products);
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
