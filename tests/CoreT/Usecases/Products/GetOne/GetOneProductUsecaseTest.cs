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
        Product first = AProduct();
        Product second = AProduct();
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
        Product product = AProduct();
        repo.Items.Add(product);

        using var cts = new CancellationTokenSource();
       
        await sut.ExecuteAsync(product.Id, cts.Token);

        Assert.Single(repo.ReceivedTokens); 
        Assert.Equal(cts.Token, repo.ReceivedTokens[0]);
    }

}