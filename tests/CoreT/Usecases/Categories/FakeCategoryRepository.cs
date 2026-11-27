namespace CoreT.Usecases.Categories;

using Core.Domain.Category;
using Core.Out.Repositories;

public class FakeCategoryRepository : ICategoryRepository
{
    public List<Category> Items { get; } = [];

    public int CreateCallCount { get; private set; }
    public List<CancellationToken> ReceivedTokens { get; private set; } = [];
    public Category? LastUpdated { get; private set; }

    public FakeCategoryRepository WithItems(params Category[] categories)
    {
        Items.AddRange(categories);
        return this;
    }

    public Task<List<Category>> GetAllAsync(bool? isActive, CancellationToken ct)
    {
        BeforeEach(ct);

        // Returns a copy, to avoid external modifications to the internal list.
        var items = Items.ToList();

        if (isActive.HasValue)
            items = [.. items.Where(c => c.IsActive == isActive)];

        return Task.FromResult(items);
    }

    public Task<Category?> GetOneAsync(Guid id, CancellationToken ct)
    {
        BeforeEach(ct);

        var category = Items.FirstOrDefault(c => c.Id == id);
        return Task.FromResult(category);
    }

    public Task<bool> ExistsByNameAsync(string name, CancellationToken ct)
    {
        BeforeEach(ct);

        var exists = Items.Any(c => c.Name == name);
        return Task.FromResult(exists);
    }

    public Task<Category> CreateAsync(Category category, CancellationToken ct)
    {
        CreateCallCount++;
        BeforeEach(ct);

        Items.Add(category);
        return Task.FromResult(category);
    }

    public async Task UpdateAsync(Category category, CancellationToken ct)
    {
        BeforeEach(ct);

        var categoryIndex = Items.FindIndex(c => c.Id == category.Id);

        Items[categoryIndex] = category;
        LastUpdated = category; 
    }

    private void BeforeEach(CancellationToken ct)
    {
        ReceivedTokens.Add(ct);
    }
}