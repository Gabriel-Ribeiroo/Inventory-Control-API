namespace CoreT.Usecases.Categories;

using Core.Domain.Category;
using Core.Out.Repositories;

public class FakeCategoryRepository : ICategoryRepository
{
    public List<Category> Items { get; } = [];

    public int CreateCallCount { get; private set; }
    public CancellationToken? LastToken { get; private set; }

    public Exception? ExceptionToThrow { get; set; }

    public FakeCategoryRepository WithItems(params Category[] categories)
    {
        Items.AddRange(categories);
        return this;
    }

    public Task<List<Category>> GetAllAsync(CancellationToken ct)
    {
        BeforeEach(ct);

        // Returns a copy, to avoid external modifications to the internal list. 
        return Task.FromResult(Items.ToList());
    }

    public Task<Category?> GetOneAsync(Guid id, CancellationToken ct)
    {
        BeforeEach(ct);

        var category = Items.FirstOrDefault(c => c.Id == id);
        return Task.FromResult(category);
    }

    public Task<Category> CreateAsync(Category category, CancellationToken ct)
    {
        CreateCallCount++;
        BeforeEach(ct);

        Items.Add(category);
        return Task.FromResult(category);
    }

    private void BeforeEach(CancellationToken ct)
    {
        LastToken = ct;

        if (ExceptionToThrow is not null)
            throw ExceptionToThrow;
    }
}