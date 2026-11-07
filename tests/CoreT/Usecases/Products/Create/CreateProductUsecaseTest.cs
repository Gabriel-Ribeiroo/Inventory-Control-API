using Core.Usecases.Products.Create;

namespace CoreT.Usecases.Products.Create;

public class CreateProductUsecaseTest
{

    private readonly FakeProductRepository repo = new();
    private readonly CreateProductUsecase sut; 

    private static CreateProductCommand Command { get; } = new("Product", "7891234567895", 100.00m, 1, Guid.CreateVersion7());

    public CreateProductUsecaseTest()
    {
        sut = new CreateProductUsecase(repo); 
    }

    [Fact]
    public async Task ExecuteAsync_ValidCommand_PersistsProductInRepo()
    {
        await sut.ExecuteAsync(Command, CancellationToken.None);

        var product = Assert.Single(repo.Items);

        Assert.Equal(Command.Name, product.Name);
        Assert.Equal(Command.Barcode, product.Barcode);
        Assert.Equal(Command.Price, product.Price);
        Assert.Equal(Command.MinimumStock, product.MinimumStock);
        Assert.Equal(Command.CategoryId, product.CategoryId);
    }

    [Fact]
    public async Task ExecuteAsync_ValidCommand_ReturnsResponseWithPersistedProduct()
    {
        var response = await sut.ExecuteAsync(Command, CancellationToken.None);

        var product = Assert.Single(repo.Items);

        Assert.Same(product, response.Product); 
    }

    [Fact]
    public async Task ExecuteAsync_RepassCancellationTokenToRepo()
    {
        using var cts = new CancellationTokenSource();

        await sut.ExecuteAsync(Command, cts.Token);

        Assert.Single(repo.ReceivedTokens); 
        Assert.Equal(cts.Token, repo.ReceivedTokens[0]); 
    }

}
