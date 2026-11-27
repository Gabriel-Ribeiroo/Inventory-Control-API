namespace CoreT.Usecases.Categories.Create;

using Core.Domain.Exceptions;
using Core.Usecases.Categories.Create;
using CoreT.Builders;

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

        Assert.Equal(2, repo.ReceivedTokens.Count);
        Assert.All(repo.ReceivedTokens, token => Assert.Equal(cts.Token, token));
    }

    [Fact]
    public async Task ExecuteAsync_NameAlreadyInUse_ThrowsConflictException()
    {
        repo.WithItems(CategoryBuilder.ACategory().WithName("Category"));
        var command = new CreateCategoryCommand("Category", "Some category");

        await Assert.ThrowsAsync<ConflictException>(() => sut.ExecuteAsync(command, CancellationToken.None));
    }

    [Fact]
    public async Task ExecuteAsync_NameAlreadyInUse_DoesNotPersistCategory()
    {
        repo.WithItems(CategoryBuilder.ACategory().WithName("Category"));
        var command = new CreateCategoryCommand("Category", "Some category");

        await Assert.ThrowsAsync<ConflictException>(() => sut.ExecuteAsync(command, CancellationToken.None));

        Assert.Equal(0, repo.CreateCallCount);
        Assert.Single(repo.Items);
    }

    [Fact]
    public async Task ExecuteAsync_DifferentNameFromExisting_PersistsCategory()
    {
        repo.WithItems(CategoryBuilder.ACategory().WithName("Other category"));
        var command = new CreateCategoryCommand("Category", "Some category");

        await sut.ExecuteAsync(command, CancellationToken.None);

        Assert.Equal(2, repo.Items.Count);
    }
    
}