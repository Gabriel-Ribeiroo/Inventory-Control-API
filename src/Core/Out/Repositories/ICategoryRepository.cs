namespace Core.Out.Repositories;

using Core.Domain.Category;

public interface ICategoryRepository
{
    Task<List<Category>> GetAllAsync(CancellationToken ct);
    Task<Category?> GetOneAsync(Guid id, CancellationToken ct);
    Task<Category> CreateAsync(Category category, CancellationToken ct);
}