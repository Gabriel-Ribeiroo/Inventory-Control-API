using Core.Domain.Exceptions;
using Core.Domain.User;
using Core.Usecases.Users.Login;

namespace CoreT.Usecases.Users.Login;

public sealed class LoginUsecaseTest
{

    private readonly FakeUserRepository repo = new(); 
    private readonly FakePasswordHasher hasher = new();
    private readonly FakeTokenGenerator tokenGenerator = new();
    private readonly LoginUsecase sut; 

    private readonly string email = "user@email.com";
    private readonly string password = "Password123@";

    private readonly User user; 

    public LoginUsecaseTest()
    {
        sut = new(repo, hasher, tokenGenerator);
        user = User.Create(email, "User", hasher.Hash(password), UserRole.Operator); 
    }

    [Fact]
    public async Task ExecuteAsync_ReturnsTokenFromGenerator()
    {
        repo.WithItems(user);

        var command = new LoginCommand(email, password);

        var result = await sut.ExecuteAsync(command, CancellationToken.None);

        Assert.Equal(FakeTokenGenerator.Token, result.Token);
        Assert.Equal(FakeTokenGenerator.ExpiresAt, result.ExpiresAt); 
    }

    [Fact]
    public async Task ExecuteAsync_PassRightDataToTokenGenerator()
    {
        repo.WithItems(user);

        var command = new LoginCommand(email, password);

        await sut.ExecuteAsync(command, CancellationToken.None);

        Assert.Same(user, tokenGenerator.LastUser); 
    }

    [Fact]
    public async Task ExecuteAsync_RepassCancellationTokenToRepo()
    {
        repo.WithItems(user);

        var command = new LoginCommand(email, password);
        using var cts = new CancellationTokenSource();

        await sut.ExecuteAsync(command, cts.Token);

        Assert.Single(repo.ReceivedTokens);
        Assert.Equal(cts.Token, repo.ReceivedTokens[0]);

    }

    [Fact]
    public async Task ExecuteAsync_UserNotFound_ThrowsUnauthorizedException()
    {
        var command = new LoginCommand(email, password);

        await Assert.ThrowsAsync<UnauthorizedException>(() => sut.ExecuteAsync(command, CancellationToken.None));
    }

    [Fact]
    public async Task ExecuteAsync_UserNotActive_ThrowsUnauthorizedException()
    {
        user.Deactivate(); 
        repo.WithItems(user);

        var command = new LoginCommand(email, password);

        await Assert.ThrowsAsync<UnauthorizedException>(() => sut.ExecuteAsync(command, CancellationToken.None));
    }

    [Fact]
    public async Task ExecuteAsync_PasswordMismatch_ThrowsUnauthorizedException()
    {
        repo.WithItems(user);

        var command = new LoginCommand(email, "Password Mismatch");

        await Assert.ThrowsAsync<UnauthorizedException>(() => sut.ExecuteAsync(command, CancellationToken.None));
    }

}