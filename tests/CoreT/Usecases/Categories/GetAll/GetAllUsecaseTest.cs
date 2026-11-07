namespace CoreT.Usecases.Categories.GetAll;

using Core.Domain.Category;
using Core.Usecases.Categories.GetAll;

public class GetAllUsecaseTest
{
    private readonly FakeCategoryRepository repo = new();
    private readonly GetAllCategoriesUsecase sut; 

    public GetAllUsecaseTest()
    {
        sut = new GetAllCategoriesUsecase(repo); 
    }

    [Fact]
    public async Task ExecuteAsync_WhenNoCategory_ReturnsEmptyArray()
    {
        var response = await sut.ExecuteAsync(CancellationToken.None);

        Assert.Empty(response.Categories);  
    }

    [Fact]
    public async Task ExecuteAsync_WhenThereAreCategories_ReturnsResponseWithCategories()
    {
        var first = Category.Create("Category 1", null);
        var second = Category.Create("Category 2", null); 
        repo.WithItems(first, second);

        var response = await sut.ExecuteAsync(CancellationToken.None);

        Assert.Equal([first, second], response.Categories); 
    }

    [Fact]
    public async Task ExecuteAsync_RepassCancellationTokenToRepo()
    {
        using var cts = new CancellationTokenSource();

        await sut.ExecuteAsync(cts.Token);

        Assert.Single(repo.ReceivedTokens);
        Assert.Equal(cts.Token, repo.ReceivedTokens[0]);
    }
}