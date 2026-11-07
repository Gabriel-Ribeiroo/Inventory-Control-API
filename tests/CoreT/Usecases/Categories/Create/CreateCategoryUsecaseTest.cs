namespace CoreT.Usecases.Categories.Create;

using Core.Usecases.Categories.Create;

public class CreateCategoryUsecaseTest
{
    private readonly FakeCategoryRepository repo = new();
    private readonly CreateCategoryUsecase sut;

    public CreateCategoryUsecaseTest()
    {
        sut = new CreateCategoryUsecase(repo);
    }

    [Fact]
    public async Task ExecuteAsync_ValidCommand_PersistsCategoryInRepo()
    {
        var command = new CreateCategoryCommand("Category", "Some category");

        await sut.ExecuteAsync(command, CancellationToken.None);

        var category = Assert.Single(repo.Items);

        Assert.Equal("Category", category.Name);
        Assert.Same("Some category", category.Description); 
    }

    [Fact] 
    public async Task ExecuteAsync_ValidCommand_ReturnsResponseWithPersistedCategory()
    {
        var command = new CreateCategoryCommand("Category", "Some category");
        var response = await sut.ExecuteAsync(command, CancellationToken.None);

        var single = Assert.Single(repo.Items);

        Assert.Equal(single, response.Category); 
    }

    [Fact] 
    public async Task ExecuteAsync_RepassCancellationTokenToRepo()
    {
        using var cts = new CancellationTokenSource();
        var command = new CreateCategoryCommand("Category", "Some category");

        await sut.ExecuteAsync(command, cts.Token);

        Assert.Single(repo.ReceivedTokens); 
        Assert.Equal(cts.Token, repo.ReceivedTokens[0]); 
    }
    
}