namespace CoreT.Usecases.Users.Login;

using Core.Domain.Exceptions;
using Core.Domain.User;
using Core.Usecases.Users.Login;

public sealed class LoginUsecaseTest
{

    private readonly FakeUserRepository repo = new(); 
    private readonly FakePasswordHasher hasher = new();
    private readonly FakeTokenGenerator tokenGenerator = new();
    private readonly LoginUsecase sut;

    private readonly User user = AUser();

    public LoginUsecaseTest()
    {
        sut = new(repo, hasher, tokenGenerator);
    }

    [Fact]
    public async Task ExecuteAsync_ReturnsTokenFromGenerator()
    {
        repo.WithItems(user);

        var command = new LoginCommand(user.Email, DefaultPassword);

        var result = await sut.ExecuteAsync(command, CancellationToken.None);

        Assert.Equal(FakeTokenGenerator.Token, result.Token);
        Assert.Equal(FakeTokenGenerator.ExpiresAt, result.ExpiresAt); 
    }

    [Fact]
    public async Task ExecuteAsync_PassRightDataToTokenGenerator()
    {
        repo.WithItems(user);

        var command = new LoginCommand(user.Email, DefaultPassword);

        await sut.ExecuteAsync(command, CancellationToken.None);

        Assert.Same(user, tokenGenerator.LastUser); 
    }

    [Fact]
    public async Task ExecuteAsync_RepassCancellationTokenToRepo()
    {
        repo.WithItems(user);

        var command = new LoginCommand(user.Email, DefaultPassword);
        using var cts = new CancellationTokenSource();

        await sut.ExecuteAsync(command, cts.Token);

        Assert.Single(repo.ReceivedTokens);
        Assert.Equal(cts.Token, repo.ReceivedTokens[0]);

    }

    [Fact]
    public async Task ExecuteAsync_UserNotFound_ThrowsUnauthorizedException()
    {
        var command = new LoginCommand(user.Email, DefaultPassword);

        await Assert.ThrowsAsync<UnauthorizedException>(() => sut.ExecuteAsync(command, CancellationToken.None));
    }

    [Fact]
    public async Task ExecuteAsync_UserNotActive_ThrowsUnauthorizedException()
    {
        user.Deactivate(); 
        repo.WithItems(user);

        var command = new LoginCommand(user.Email, DefaultPassword);

        await Assert.ThrowsAsync<UnauthorizedException>(() => sut.ExecuteAsync(command, CancellationToken.None));
    }

    [Fact]
    public async Task ExecuteAsync_PasswordMismatch_ThrowsUnauthorizedException()
    {
        repo.WithItems(user);

        var command = new LoginCommand(user.Email, "Password Mismatch");

        await Assert.ThrowsAsync<UnauthorizedException>(() => sut.ExecuteAsync(command, CancellationToken.None));
    }

}