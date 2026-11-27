namespace Core.Out.Repositories; 

using Core.Domain.Product;

public interface IProductRepository {
    Task<Product> CreateAsync(Product product, CancellationToken ct);
    Task<List<Product>> GetAllAsync(bool? isActive, bool? lowStock, Guid? categoryId, CancellationToken ct);
    Task<Product?> GetOneAsync(Guid id, CancellationToken ct);
    Task<bool> ExistsByBarcodeAsync(string barcode, CancellationToken ct);
    Task UpdateAsync(Product product, CancellationToken ct);
    void RegisterUpdate(Product product); 
}