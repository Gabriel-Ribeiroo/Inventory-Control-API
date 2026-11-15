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
        Category category = ACategory().Inactive();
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

    [Fact]
    public async Task ExecuteAsync_RepassCancellationTokenToRepo()
    {
        Category category = ACategory();
        repo.WithItems(category);

        using var cts = new CancellationTokenSource();

        await sut.ExecuteAsync(category.Id, cts.Token);

        Assert.Equal(2, repo.ReceivedTokens.Count);
        Assert.All(repo.ReceivedTokens, token => Assert.Equal(cts.Token, token));
    }

}
