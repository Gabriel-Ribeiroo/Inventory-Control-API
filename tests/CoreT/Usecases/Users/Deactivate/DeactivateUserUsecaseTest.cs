namespace CoreT.Usecases.Users.Deactivate;

using Core.Domain.Exceptions;
using Core.Domain.User;
using Core.Usecases.Users.Deactivate;

public sealed class DeactivateUserUsecaseTest
{

    private readonly FakeUserRepository repo = new();
    private readonly DeactivateUserUsecase sut;

    private readonly Guid requesterId = Guid.CreateVersion7();

    public DeactivateUserUsecaseTest()
    {
        sut = new(repo);
    }

    [Fact]
    public async Task ExecuteAsync_WhenUserIsActive_CallsUpdate()
    {
        User user = AUser();
        repo.WithItems(user);

        await sut.ExecuteAsync(user.Id, requesterId, CancellationToken.None);

        Assert.NotNull(repo.LastUpdated);
        Assert.Same(user, repo.LastUpdated);

        Assert.False(user.IsActive);
        Assert.False(repo.WasActiveOnUpdate);
    }

    [Fact]
    public async Task ExecuteAsync_WhenUserAlreadyDeactivated_ReturnsWithoutUpdating()
    {
        User user = AUser().Inactive();
        repo.WithItems(user);

        await sut.ExecuteAsync(user.Id, requesterId, CancellationToken.None);
        Assert.Null(repo.LastUpdated);
    }

    [Fact]
    public async Task ExecuteAsync_RepassCancellationTokenToRepo()
    {
        User user = AUser();
        repo.WithItems(user);

        using var cts = new CancellationTokenSource();

        await sut.ExecuteAsync(user.Id, requesterId, cts.Token);

        Assert.Equal(2, repo.ReceivedTokens.Count);
        Assert.All(repo.ReceivedTokens, token => Assert.Equal(cts.Token, token));
    }

    [Fact]
    public async Task ExecuteAsync_WhenUserNotFound_ThrowsNotFoundException()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => sut.ExecuteAsync(Guid.Empty, requesterId, CancellationToken.None));
    }

    [Fact]
    public async Task ExecuteAsync_WhenRequesterDeactivatesSelf_ThrowsConflictException()
    {
        User admin = AUser().AsAdmin();
        repo.WithItems(admin);

        await Assert.ThrowsAsync<ConflictException>(() => sut.ExecuteAsync(admin.Id, admin.Id, CancellationToken.None));
    }

    [Fact]
    public async Task ExecuteAsync_WhenRequesterDeactivatesSelf_DoesNotTouchRepo()
    {
        User admin = AUser().AsAdmin();
        repo.WithItems(admin);

        await Assert.ThrowsAsync<ConflictException>(() => sut.ExecuteAsync(admin.Id, admin.Id, CancellationToken.None));

        Assert.Empty(repo.ReceivedTokens);
        Assert.Null(repo.LastUpdated);
        Assert.True(admin.IsActive);
    }

}
