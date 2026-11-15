namespace CoreT.Usecases.Users.Activate;

using Core.Domain.Exceptions;
using Core.Domain.User;
using Core.Usecases.Users.Activate;

public sealed class ActivateUserUsecaseTest
{

    private readonly FakeUserRepository repo = new();
    private readonly ActivateUserUsecase sut;

    public ActivateUserUsecaseTest()
    {
        sut = new(repo);
    }

    [Fact]
    public async Task ExecuteAsync_WhenUserIsDeactivated_CallsUpdate()
    {
        User user = AUser().Inactive();
        repo.WithItems(user);

        await sut.ExecuteAsync(user.Id, CancellationToken.None);

        Assert.NotNull(repo.LastUpdated);
        Assert.Same(user, repo.LastUpdated); 

        Assert.True(user.IsActive); 
        Assert.True(repo.WasActiveOnUpdate); 
    }

    [Fact]
    public async Task ExecuteAsync_WhenUserAlreadyActive_ReturnsWithoutUpdating()
    {
        User user = AUser();
        repo.WithItems(user);

        await sut.ExecuteAsync(user.Id, CancellationToken.None);
        Assert.Null(repo.LastUpdated);
    }

    [Fact]
    public async Task ExecuteAsync_RepassCancellationTokenToRepo()
    {
        User user = AUser().Inactive();
        repo.WithItems(user);

        using var cts = new CancellationTokenSource();

        await sut.ExecuteAsync(user.Id, cts.Token);

        Assert.Equal(2, repo.ReceivedTokens.Count);
        Assert.All(repo.ReceivedTokens, token => Assert.Equal(cts.Token, token));
    } 

    [Fact]
    public async Task ExecuteAsync_WhenUserNotFound_ThrowsNotFoundException()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => sut.ExecuteAsync(Guid.Empty, CancellationToken.None));
    }



}
