namespace CoreT.Usecases.Users.Activate;

using Core.Domain.Exceptions;
using Core.Domain.User;
using Core.Usecases.Users.Activate;

public sealed class ActivateUserUsecaseTest
{

    private readonly FakeUserRepository repo = new();
    private readonly FakePasswordHasher hasher = new();
    private readonly ActivateUserUsecase sut;

    private readonly User user;

    public ActivateUserUsecaseTest()
    {
        sut = new(repo);

        // On creating user is by default active
        user = User.Create("user@email.com", "User", hasher.Hash("Password123@"), UserRole.Operator);
    }

    [Fact]
    public async Task ExecuteAsync_WhenUserIsDeactivated_CallsUpdate()
    {
        user.Deactivate(); 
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
        repo.WithItems(user);

        await sut.ExecuteAsync(user.Id, CancellationToken.None);
        Assert.Null(repo.LastUpdated);
    }

    [Fact]
    public async Task ExecuteAsync_RepassCancellationTokenToRepo()
    {
        user.Deactivate();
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
