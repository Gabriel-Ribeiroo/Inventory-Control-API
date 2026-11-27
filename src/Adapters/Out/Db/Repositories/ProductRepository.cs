namespace Adapters.Out.Db.Repositories;

using Core.Domain.Product;
using Core.Out.Repositories;
using Microsoft.EntityFrameworkCore;

public class ProductRepository(AppDbContext db) : IProductRepository 
{

    public async Task<Product> CreateAsync(Product product, CancellationToken ct)
    {
        db.Products.Add(product);
        await db.SaveChangesAsync(ct);

        return product; 
    }

    public async Task<List<Product>> GetAllAsync(bool? isActive, bool? lowStock, Guid? categoryId, CancellationToken ct)
    {
        var query = db.Products.AsNoTracking();

        if (isActive.HasValue)
            query = query.Where(p => p.IsActive == isActive.Value);

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId);

        if (lowStock == true)
            query = query
                .Where(p => p.CurrentStock < p.MinimumStock)
                .OrderByDescending(p => p.MinimumStock - p.CurrentStock);
        else if (lowStock == false)
            query = query.Where(p => p.CurrentStock >= p.MinimumStock);

        return await query.ToListAsync(ct);
    }

    public async Task<Product?> GetOneAsync(Guid id, CancellationToken ct)
    {
        return await db.Products.FindAsync([id], ct);
    }

    public async Task<bool> ExistsByBarcodeAsync(string barcode, CancellationToken ct)
    {
        return await db.Products.AnyAsync(p => p.Barcode == barcode, ct);
    }

    public async Task UpdateAsync(Product product, CancellationToken ct)
    {
        await db.SaveChangesAsync(ct); 
    }

    public void RegisterUpdate(Product product)
    {
        db.Products.Update(product); 
    }

}