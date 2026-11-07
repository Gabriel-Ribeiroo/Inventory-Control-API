namespace CoreT.Usecases.Categories.GetOne;

using Core.Domain.Category;
using Core.Domain.Exceptions;
using Core.Usecases.Categories.GetOne;

public class GetOneUsecaseTest
{
    private readonly FakeCategoryRepository repo = new(); 
    private readonly GetOneCategoryUsecase sut; 

    public GetOneUsecaseTest()
    {
        sut = new GetOneCategoryUsecase(repo);
    }

    [Fact]
    public async Task ExecuteAsync_CategoryFound_ReturnsResponseWithCategory()
    {
        var category = Category.Create("Category 1", "Some description");
        repo.WithItems(Category.Create("Category 2", null), category);

        var response = await sut.ExecuteAsync(category.Id, CancellationToken.None);

        Assert.Same(category, response.Category); 
    }

    [Fact]
    public async Task ExecuteAsync_CategoryNotFound_ThrowsNotFoundException()
    {
        var id = Guid.Empty;

        await Assert.ThrowsAsync<NotFoundException>(() => sut.ExecuteAsync(id, CancellationToken.None));
    }

    [Fact]
    public async Task ExecuteAsync_RepassCancellationTokenToRepo()
    {
        using var cts = new CancellationTokenSource();

        var category = Category.Create("Category", "Some description"); 
        repo.WithItems(category);

        await sut.ExecuteAsync(category.Id, cts.Token);

        Assert.Single(repo.ReceivedTokens);
        Assert.Equal(cts.Token, repo.ReceivedTokens[0]);
    }

}
