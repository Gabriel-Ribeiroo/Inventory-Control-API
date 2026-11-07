namespace CoreT.Usecases.Categories.Deactivate;

using Core.Domain.Category;
using Core.Domain.Exceptions;
using Core.Usecases.Categories.Deactivate;

public class DeactivateCategoryUsecaseTest
{

    private readonly FakeCategoryRepository repo = new();
    private readonly DeactivateCategoryUsecase sut; 
    
    public DeactivateCategoryUsecaseTest()
    {
        sut = new DeactivateCategoryUsecase(repo);
    }

    [Fact] 
    public async Task ExecuteAsync_CategoryFound_DeactivatesCategory()
    {
        var category = Category.Create("Category", "Some description"); 
        repo.WithItems(category);

        await sut.ExecuteAsync(category.Id, CancellationToken.None);

        Assert.NotNull(repo.LastUpdated);
        Assert.False(repo.LastUpdated.IsActive); 
    }

    [Fact]
    public async Task ExecuteAsync_CategoryNotFound_ReturnsNotFoundException()
    {
        var id = Guid.Empty; 

        await Assert.ThrowsAsync<NotFoundException>(() => sut.ExecuteAsync(id, CancellationToken.None)); 
    }

}
