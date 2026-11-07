namespace CoreT.Usecases.Products.GetOne;

using Core.Domain.Exceptions;
using Core.Domain.Product;
using Core.Usecases.Products.GetOne;

public class GetOneProductUsecaseTest
{
    private readonly FakeProductRepository repo = new();
    private readonly GetOneProductUsecase sut; 

    public GetOneProductUsecaseTest()
    {
        sut = new GetOneProductUsecase(repo); 
    }

    [Fact]
    public async Task ExecuteAsync_ProductFound_ReturnsResponseWithProduct()
    {
        var first = Product.Create("Product 1", "7891234567895", 10.0m, 5, Guid.NewGuid());
        var second = Product.Create("Product 2", "7894561239879", 20.0m, 10, Guid.NewGuid());
        repo.WithItems(first, second);

        var response = await sut.ExecuteAsync(second.Id, CancellationToken.None);
        Assert.Same(second, response.Product);
    }

    [Fact]
    public async Task ExecuteAsync_ProductNotFound_Throws_NotFoundException()
    {
        var id = Guid.Empty;

        await Assert.ThrowsAsync<NotFoundException>(() => sut.ExecuteAsync(id, CancellationToken.None)); 
    }

    [Fact]
    public async Task ExecuteAsync_RepassCancellationTokenToRepo()
    {
        var product = Product.Create("Product 1", "7891234567895", 10.0m, 5, Guid.NewGuid());
        repo.Items.Add(product);

        using var cts = new CancellationTokenSource();
       
        await sut.ExecuteAsync(product.Id, cts.Token);

        Assert.Single(repo.ReceivedTokens); 
        Assert.Equal(cts.Token, repo.ReceivedTokens[0]);
    }

}