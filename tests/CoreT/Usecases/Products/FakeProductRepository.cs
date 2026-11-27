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

    public Task<List<Product>> GetAllAsync(bool? isActive, bool? lowStock, Guid? categoryId, CancellationToken ct)
    {
        BeforeEach(ct);

        var items = Items.ToList();

        if (isActive.HasValue)
            items = [..items.Where(p => p.IsActive == isActive)];

        if (categoryId.HasValue)
            items = [.. items.Where(p => p.CategoryId == categoryId)];

        if (lowStock == true)
            items = [.. items
                .Where(p => p.CurrentStock < p.MinimumStock)
                .OrderByDescending(p => p.MinimumStock - p.CurrentStock)];
        else if (lowStock == false)
            items = [.. items.Where(p => p.CurrentStock >= p.MinimumStock)];

        return Task.FromResult(items);
    }

    public Task<Product?> GetOneAsync(Guid id, CancellationToken ct)
    {
        BeforeEach(ct);
        var product = Items.FirstOrDefault(i => i.Id == id);

        return Task.FromResult(product); 
    }

    public Task<bool> ExistsByBarcodeAsync(string barcode, CancellationToken ct)
    {
        BeforeEach(ct);

        var exists = Items.Any(p => p.Barcode == barcode);
        return Task.FromResult(exists);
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