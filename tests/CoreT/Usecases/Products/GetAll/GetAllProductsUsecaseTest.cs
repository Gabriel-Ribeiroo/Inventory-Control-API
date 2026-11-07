namespace CoreT.Usecases.Products.GetAll;

using Core.Domain.Product;
using Core.Usecases.Products.GetAll;

public class GetAllProductsUsecaseTest
{

    private readonly FakeProductRepository repo = new();
    private readonly GetAllProductsUsecase sut; 

    public GetAllProductsUsecaseTest()
    {
        sut = new GetAllProductsUsecase(repo); 
    }

    [Fact]
    public async Task ExecuteAsync_WhenNoProduct_ReturnsEmptyArray()
    {
        var response = await sut.ExecuteAsync(CancellationToken.None);

        Assert.Empty(response.Products); 
    }

    [Fact]
    public async Task ExecuteAsync_WhenThereAreProducts_ReturnsResponseWithProducts()
    {
        var first = Product.Create("Product 1", "7891234567895", 100.00m, 1, Guid.CreateVersion7());
        var second = Product.Create("Product 2", "7894561239879", 100.00m, 1, Guid.CreateVersion7());

        repo.WithItems(first, second);

        var response = await sut.ExecuteAsync(CancellationToken.None);

        Assert.Equal([first, second], response.Products);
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
