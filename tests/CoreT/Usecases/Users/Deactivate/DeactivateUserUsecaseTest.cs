namespace CoreT.Usecases.Users.Deactivate;

using Core.Domain.Exceptions;
using Core.Domain.User;
using Core.Usecases.Users.Deactivate;

public sealed class DeactivateUserUsecaseTest
{

    private readonly FakeUserRepository repo = new();
    private readonly FakePasswordHasher hasher = new();
    private readonly DeactivateUserUsecase sut;

    private readonly User user;
    private readonly Guid requesterId = Guid.CreateVersion7();

    public DeactivateUserUsecaseTest()
    {
        sut = new(repo);

        // On creating user is by default active
        user = User.Create("user@email.com", "User", hasher.Hash("Password123@"), UserRole.Operator);
    }

    [Fact]
    public async Task ExecuteAsync_WhenUserIsActive_CallsUpdate()
    {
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
        user.Deactivate();
        repo.WithItems(user);

        await sut.ExecuteAsync(user.Id, requesterId, CancellationToken.None);
        Assert.Null(repo.LastUpdated);
    }

    [Fact]
    public async Task ExecuteAsync_RepassCancellationTokenToRepo()
    {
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
        var admin = User.Create("admin@email.com", "Admin", hasher.Hash("Password123@"), UserRole.Admin);
        repo.WithItems(admin);

        await Assert.ThrowsAsync<ConflictException>(() => sut.ExecuteAsync(admin.Id, admin.Id, CancellationToken.None));
    }

    [Fact]
    public async Task ExecuteAsync_WhenRequesterDeactivatesSelf_DoesNotTouchRepo()
    {
        var admin = User.Create("admin@email.com", "Admin", hasher.Hash("Password123@"), UserRole.Admin);
        repo.WithItems(admin);

        await Assert.ThrowsAsync<ConflictException>(() => sut.ExecuteAsync(admin.Id, admin.Id, CancellationToken.None));

        Assert.Empty(repo.ReceivedTokens);
        Assert.Null(repo.LastUpdated);
        Assert.True(admin.IsActive);
    }

}
