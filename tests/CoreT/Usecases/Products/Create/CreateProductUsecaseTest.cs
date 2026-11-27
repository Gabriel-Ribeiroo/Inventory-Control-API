using Core.Domain.Exceptions;
using Core.Usecases.Products.Create;
using CoreT.Builders;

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

        Assert.Equal(2, repo.ReceivedTokens.Count);
        Assert.All(repo.ReceivedTokens, token => Assert.Equal(cts.Token, token));
    }

    [Fact]
    public async Task ExecuteAsync_BarcodeAlreadyInUse_ThrowsConflictException()
    {
        repo.WithItems(ProductBuilder.AProduct().WithBarcode(Command.Barcode));

        await Assert.ThrowsAsync<ConflictException>(() => sut.ExecuteAsync(Command, CancellationToken.None));
    }

    [Fact]
    public async Task ExecuteAsync_BarcodeAlreadyInUse_DoesNotPersistProduct()
    {
        var existing = ProductBuilder.AProduct().WithBarcode(Command.Barcode).Build();
        repo.WithItems(existing);

        await Assert.ThrowsAsync<ConflictException>(() => sut.ExecuteAsync(Command, CancellationToken.None));

        var single = Assert.Single(repo.Items);
        Assert.Same(existing, single);
    }

    [Fact]
    public async Task ExecuteAsync_DifferentBarcodeFromExisting_PersistsProduct()
    {
        repo.WithItems(ProductBuilder.AProduct().WithBarcode("7891000000014"));

        await sut.ExecuteAsync(Command, CancellationToken.None);

        Assert.Equal(2, repo.Items.Count);
    }

}
