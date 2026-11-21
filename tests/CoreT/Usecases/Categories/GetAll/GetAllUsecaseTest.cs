namespace CoreT.Usecases.Categories.GetAll;

using Core.Domain.Category;
using Core.Usecases.Categories.GetAll;

public class GetAllUsecaseTest
{
    private readonly FakeCategoryRepository repo = new();
    private readonly GetAllCategoriesUsecase sut;

    private readonly GetAllCategoriesQuery nullQuery = new(null);

    public GetAllUsecaseTest()
    {
        sut = new GetAllCategoriesUsecase(repo);
    }

    [Fact]
    public async Task ExecuteAsync_WhenNoCategory_ReturnsEmptyArray()
    {
        var response = await sut.ExecuteAsync(nullQuery, CancellationToken.None);

        Assert.Empty(response.Categories);
    }

    [Fact]
    public async Task ExecuteAsync_WhenThereAreCategories_ReturnsResponseWithCategories()
    {
        Category first = ACategory();
        Category second = ACategory().Inactive();
        repo.WithItems(first, second);

        var response = await sut.ExecuteAsync(nullQuery, CancellationToken.None);

        Assert.Equal([first, second], response.Categories);
    }

    [Fact]
    public async Task ExecuteAsync_WhenIsActiveTrue_ReturnsOnlyActiveCategories()
    {
        Category first = ACategory();
        Category second = ACategory().Inactive();
        Category third = ACategory();
        repo.WithItems(first, second, third);

        var response = await sut.ExecuteAsync(new GetAllCategoriesQuery(true), CancellationToken.None);

        Assert.Equal([first, third], response.Categories);
    }

    [Fact]
    public async Task ExecuteAsync_WhenIsActiveFalse_ReturnsOnlyDeactivatedCategories()
    {
        Category first = ACategory().Inactive();
        Category second = ACategory();
        Category third = ACategory().Inactive();
        repo.WithItems(first, second, third);

        var response = await sut.ExecuteAsync(new GetAllCategoriesQuery(false), CancellationToken.None);

        Assert.Equal([first, third], response.Categories);
    }

    [Fact]
    public async Task ExecuteAsync_RepassCancellationTokenToRepo()
    {
        using var cts = new CancellationTokenSource();

        await sut.ExecuteAsync(nullQuery, cts.Token);

        Assert.Single(repo.ReceivedTokens);
        Assert.Equal(cts.Token, repo.ReceivedTokens[0]);
    }
}
