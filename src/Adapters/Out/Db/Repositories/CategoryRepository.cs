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

    public async Task<List<Category>> GetAllAsync(CancellationToken ct)
    {
        return await db.Categories.ToListAsync(ct);
    }

    public async Task<Category?> GetOneAsync(Guid id, CancellationToken ct)
    {
        return await db.Categories.FindAsync([id], ct);
    }

    public async Task UpdateAsync(Category category, CancellationToken ct)
    {
        await db.SaveChangesAsync(ct);
    }
   
}