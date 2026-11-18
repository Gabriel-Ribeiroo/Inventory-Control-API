using Core.Domain.Product;
using Core.Out.Repositories;

namespace CoreT.Usecases.Products;

public sealed class FakeProductRepository : IProductRepository
{

    public List<Product> Items { get; } = []; 
    public List<CancellationToken> ReceivedTokens { get; private set; } = [];
    public Product? LastUpdated { get; private set; }
    public List<Product> RegisteredUpdates { get; } = [];

    public Task<Product> CreateAsync(Product product, CancellationToken ct)
    {
        BeforeEach(ct);

        Items.Add(product);

        return Task.FromResult(product); 
    } 

    public Task<List<Product>> GetAllAsync(CancellationToken ct)
    {
        BeforeEach(ct);

        return Task.FromResult(Items.ToList()); 
    }

    public Task<Product?> GetOneAsync(Guid id, CancellationToken ct)
    {
        BeforeEach(ct);
        var product = Items.FirstOrDefault(i => i.Id == id);

        return Task.FromResult(product); 
    }

    public Task<List<Product>> GetAllWithLowStockAsync(CancellationToken ct)
    {
        BeforeEach(ct);

        var products = Items.Where(p => p.CurrentStock < p.MinimumStock).ToList();

        return Task.FromResult(products); 
    }

    public Task UpdateAsync(Product product, CancellationToken ct)
    {
        BeforeEach(ct);

        var productIndex = Items.FindIndex(p => p.Id == product.Id);

        Items[productIndex] = product;
        LastUpdated = product;

        return Task.CompletedTask; 
    }

    public void RegisterUpdate(Product product)
    {
        RegisteredUpdates.Add(product);
    }

    private void BeforeEach(CancellationToken ct)
    {
        ReceivedTokens.Add(ct); 
    }

    public void WithItems(params Product[] products)
    {
        Items.AddRange(products);
    }

}