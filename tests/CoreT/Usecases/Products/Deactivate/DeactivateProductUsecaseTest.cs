namespace CoreT.Usecases.Products.Deactivate;

using Core.Domain.Exceptions;
using Core.Domain.Product;
using Core.Usecases.Products.Deactivate;

public class DeactivateProductUsecaseTest
{

    private readonly FakeProductRepository repo = new();
    private readonly DeactivateProductUsecase sut;

    public DeactivateProductUsecaseTest()
    {
        sut = new DeactivateProductUsecase(repo);
    }

    [Fact]
    public async Task ExecuteAsync_ProductFound_DeactivatesProduct()
    {
        var product = Product.Create("Product 1", "7891234567895", 10.0m, 5, Guid.NewGuid());
        repo.WithItems(product);

        await sut.ExecuteAsync(product.Id, CancellationToken.None);

        Assert.NotNull(repo.LastUpdated);
        Assert.False(repo.LastUpdated.IsActive);
    }

    [Fact]
    public async Task ExecuteAsync_ProductNotFound_ThrowsNotFoundException()
    {
        var id = Guid.Empty;

        await Assert.ThrowsAsync<NotFoundException>(() => sut.ExecuteAsync(id, CancellationToken.None));
    }

    [Fact]
    public async Task ExecuteAsync_RepassCancellationTokenToRepo()
    {
        var product = Product.Create("Product 1", "7891234567895", 10.0m, 5, Guid.NewGuid());
        repo.WithItems(product);

        using var cts = new CancellationTokenSource();

        await sut.ExecuteAsync(product.Id, cts.Token);

        Assert.Equal(2, repo.ReceivedTokens.Count);
        Assert.All(repo.ReceivedTokens, token => Assert.Equal(token, cts.Token)); 
    }

}
