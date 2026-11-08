namespace CoreT.Usecases.Users.SeedAdmin;

using Core.Domain.Exceptions;
using Core.Domain.User;
using Core.Usecases.Users.SeedAdmin;

public class SeedAdminUsecaseTest
{

    private readonly FakeUserRepository repo = new();
    private readonly FakePasswordHasher hasher = new();
    private readonly SeedAdminUsecase sut;

    private readonly string name = "Username";
    private readonly string email = "user@email.com";
    private readonly string password = "Password123@";
    
    public SeedAdminUsecaseTest()
    {
        sut = new(repo, hasher); 
    }

    [Fact]
    public async Task ExecuteAsync_PassRightDataToRepo()
    {
        var command = new SeedAdminCommand(Name: name, Email: email, Password: password);

        await sut.ExecuteAsync(command, CancellationToken.None);

        var user = Assert.Single(repo.Items);

        Assert.Equal(command.Name, user.Name);
        Assert.Equal(command.Email, user.Email);
        Assert.Equal(hasher.Hash(command.Password!), user.PasswordHash);
        Assert.Equal(UserRole.Admin, user.Role);    
    }

    [Fact] 
    public async Task ExecuteAsync_ThereIsAlreadyAdminUser_ReturnsWithoutCreatingNewUser()
    {
        var user = User.Create(email, name, hasher.Hash(password), UserRole.Admin);
        repo.WithItems(user);

        var command = new SeedAdminCommand(email, password, name);

        await sut.ExecuteAsync(command, CancellationToken.None);

        Assert.Single(repo.Items);
        Assert.Same(user, repo.Items[0]);
    }

    [Fact]
    public async Task Execute_Async_RepassCancellationTokenToRepo()
    {
        var command = new SeedAdminCommand(email, password, name);
        using var cts = new CancellationTokenSource(); 

        await sut.ExecuteAsync(command, cts.Token);

        Assert.Equal(2, repo.ReceivedTokens.Count);
        Assert.All(repo.ReceivedTokens, token => Assert.Equal(token, cts.Token)); 
    }

    [Fact]
    public async Task ExecuteAsync_MissingEmail_ThrowsInvalidOperation()
    {
        var command = new SeedAdminCommand(null, name, password); 

        await Assert.ThrowsAsync<InvalidOperationException>(() => sut.ExecuteAsync(command, CancellationToken.None)); 
    }

    [Fact]
    public async Task ExecuteAsync_MissingPassword_ThrowsInvalidOperation()
    {
        var command = new SeedAdminCommand(email, null, name);

        await Assert.ThrowsAsync<InvalidOperationException>(() => sut.ExecuteAsync(command, CancellationToken.None));
    }

    [Fact]
    public async Task ExecuteAsync_MissingName_ThrowsInvalidOperation()
    {
        var command = new SeedAdminCommand(email, password, null);

        await Assert.ThrowsAsync<InvalidOperationException>(() => sut.ExecuteAsync(command, CancellationToken.None));
    }

    [Fact] 
    public async Task ExecuteAsync_InvalidPassword_ThrowsInvalidValidationException()
    {
        var command = new SeedAdminCommand(email, Password: "123", name);

        await Assert.ThrowsAsync<ValidationException>(() => sut.ExecuteAsync(command, CancellationToken.None)); 
    }

}
