namespace CoreT.Usecases.Users.Register;

using Core.Domain.Exceptions;
using Core.Domain.User;
using Core.Usecases.Users.Register;

public sealed class RegisterUsecaseTest
{

    private readonly FakeUserRepository repo = new();
    private readonly FakePasswordHasher hasher = new();
    private readonly RegisterUsecase sut;

    private readonly string email = "user@email.com";
    private readonly string password = "Password123@";
    private readonly string name = "User"; 

    private readonly User user;

    public RegisterUsecaseTest()
    {
        sut = new(repo, hasher);
        user = User.Create(email, "User", hasher.Hash(password), UserRole.Operator);
    }

    [Fact]
    public async Task ExecuteAsync_ValidCommand_ReturnsUser()
    {
        repo.WithItems(User.Create("otheruser@email.com", "User", password, UserRole.Operator));

        var command = new RegisterCommand(email, password, name);

        var user = (await sut.ExecuteAsync(command, CancellationToken.None)).User;

        Assert.NotEqual(Guid.Empty, user.Id); 
        Assert.Equal(command.Email, user.Email);
        Assert.Equal(command.Name, user.Name);
        Assert.Equal(UserRole.Operator, user.Role); 
        Assert.True(user.IsActive);      
    }

    [Fact]
    public async Task ExecuteAsync_PassRightDataToCreate() 
    {
        var command = new RegisterCommand(email, password, name);
       
        await sut.ExecuteAsync(command, CancellationToken.None);

        var user = Assert.Single(repo.Items);

        Assert.Equal(command.Email, user.Email);
        Assert.Equal(command.Name, user.Name);
        Assert.Equal(hasher.Hash(command.Password), user.PasswordHash); 
    }

    [Fact]
    public async Task ExecuteAsync_RepassTokenToRepo()
    {
        var command = new RegisterCommand(email, password, name);
        using var cts = new CancellationTokenSource();

        await sut.ExecuteAsync(command, cts.Token);

        Assert.Equal(2, repo.ReceivedTokens.Count);
        Assert.All(repo.ReceivedTokens, token => Assert.Equal(cts.Token, token));
    }

    [Fact]
    public async Task ExecuteAsync_EmailAlreadyInUse_ThrowsConflictException() {
        repo.WithItems(user); 
        
        var command = new RegisterCommand(email, password, name);

        await Assert.ThrowsAsync<ConflictException>(() => sut.ExecuteAsync(command, CancellationToken.None));
    }

    [Fact]
    public async Task ExecuteAsync_InvalidPassword_ThrowsValidationException()
    {
        var command = new RegisterCommand(email, "123", name);

        await Assert.ThrowsAsync<ValidationException>(() => sut.ExecuteAsync(command, CancellationToken.None));
    }

}