namespace CoreT.Usecases.Products.GetAllWithLowStock;

using Core.Domain.Product;
using Core.Usecases.Products.GetAllWithLowStock;

public class GetAllProductsWithLowStockTest
{

    private readonly FakeProductRepository repo = new();
    private readonly GetAllProductsWithLowStockUsecase sut; 
    
    public GetAllProductsWithLowStockTest()
    {
        sut = new GetAllProductsWithLowStockUsecase(repo); 
    }

    [Fact]
    public async Task ExecuteAsync_WhenNoProduct_ReturnsEmptyArray()
    {
        var response = await sut.ExecuteAsync(CancellationToken.None);

        Assert.Empty(response.Products); 
    }

    [Fact]
    public async Task ExecuteAsync_WhenThereAreProducts_ReturnsArrayWithLowStockProducts()
    {
        Product first = AProduct().WithStock(200).Build();
        Product second = AProduct();
        Product third = AProduct();

        repo.WithItems(first, second, third);

        var response = await sut.ExecuteAsync(CancellationToken.None);

        Assert.NotEmpty(response.Products);
        Assert.Equal([second, third], response.Products); 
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