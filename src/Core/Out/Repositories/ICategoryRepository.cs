namespace Core.Out.Repositories;

using Core.Domain.Category;

public interface ICategoryRepository
{
    Task<List<Category>> GetAllAsync(bool? isActive, CancellationToken ct);
    Task<Category?> GetOneAsync(Guid id, CancellationToken ct);
    Task<bool> ExistsByNameAsync(string name, CancellationToken ct);
    Task<Category> CreateAsync(Category category, CancellationToken ct);
    Task UpdateAsync(Category category, CancellationToken ct); 

}