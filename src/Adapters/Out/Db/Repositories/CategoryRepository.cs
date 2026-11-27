using Core.Domain.Category;
using Core.Out.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Adapters.Out.Db.Repositories;

public sealed class CategoryRepository(AppDbContext db) : ICategoryRepository 
{
    
    public async Task<Category> CreateAsync(Category category, CancellationToken ct)
    {
        db.Categories.Add(category);
        await db.SaveChangesAsync(ct);

        return category; 
    }

    public async Task<List<Category>> GetAllAsync(bool? isActive, CancellationToken ct)
    {
        var query = db.Categories.AsNoTracking();

        if (isActive.HasValue)
            query = query.Where(c => c.IsActive == isActive);

        return await query.ToListAsync(ct); 
    }

    public async Task<Category?> GetOneAsync(Guid id, CancellationToken ct)
    {
        return await db.Categories.FindAsync([id], ct);
    }

    public async Task<bool> ExistsByNameAsync(string name, CancellationToken ct)
    {
        return await db.Categories.AnyAsync(c => c.Name == name, ct);
    }

    public async Task UpdateAsync(Category category, CancellationToken ct)
    {
        await db.SaveChangesAsync(ct);
    }
   
}