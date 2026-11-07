namespace CoreT.Usecases.Categories.Activate;

using Core.Domain.Category;
using Core.Domain.Exceptions;
using Core.Usecases.Categories.Activate;

public class ActivateCategoryUsecaseTest
{

    private readonly FakeCategoryRepository repo = new();
    private readonly ActivateCategoryUsecase sut;

    public ActivateCategoryUsecaseTest()
    {
        sut = new ActivateCategoryUsecase(repo);
    }

    [Fact]
    public async Task ExecuteAsync_CategoryFound_ActivatesCategory()
    {
        var category = Category.Create("Category", "Some description");
        category.Deactivate();

        repo.WithItems(category);

        await sut.ExecuteAsync(category.Id, CancellationToken.None);

        Assert.NotNull(repo.LastUpdated);
        Assert.True(repo.LastUpdated.IsActive);
    }

    [Fact]
    public async Task ExecuteAsync_CategoryNotFound_ReturnsNotFoundException()
    {
        var id = Guid.Empty;

        await Assert.ThrowsAsync<NotFoundException>(() => sut.ExecuteAsync(id, CancellationToken.None));
    }

}
