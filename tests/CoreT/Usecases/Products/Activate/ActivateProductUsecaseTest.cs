namespace CoreT.Usecases.Products.Activate;

using Core.Domain.Exceptions;
using Core.Domain.Product;
using Core.Usecases.Products.Activate;

public class ActivateProductUsecaseTest
{

    private readonly FakeProductRepository repo = new();
    private readonly ActivateProductUsecase sut;

    public ActivateProductUsecaseTest()
    {
        sut = new ActivateProductUsecase(repo);
    }

    [Fact]
    public async Task ExecuteAsync_ProductFound_ActivatesProduct()
    {
        Product product = AProduct().Inactive();
        repo.WithItems(product);

        await sut.ExecuteAsync(product.Id, CancellationToken.None);

        Assert.NotNull(repo.LastUpdated);
        Assert.True(repo.LastUpdated.IsActive);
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
        Product product = AProduct();
        repo.WithItems(product);

        using var cts = new CancellationTokenSource();

        await sut.ExecuteAsync(product.Id, cts.Token);

        Assert.Equal(2, repo.ReceivedTokens.Count);
        Assert.All(repo.ReceivedTokens, token => Assert.Equal(token, cts.Token));
    }

}
