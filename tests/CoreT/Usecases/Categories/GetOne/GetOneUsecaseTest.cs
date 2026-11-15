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
        Category category = ACategory();
        repo.WithItems(ACategory(), category);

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

        Category category = ACategory();
        repo.WithItems(category);

        await sut.ExecuteAsync(category.Id, cts.Token);

        Assert.Single(repo.ReceivedTokens);
        Assert.Equal(cts.Token, repo.ReceivedTokens[0]);
    }

}
