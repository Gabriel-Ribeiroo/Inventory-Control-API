namespace CoreT.Domain.User;

using Core.Domain.User;
using Core.Domain.Exceptions;

public class UserTest
{
    private readonly string validEmail = "joao@empresa.com";
    private readonly string validName = "João Silva";
    private readonly string validPasswordHash = "hashed-password";
    private readonly UserRole validRole = UserRole.Operator;

    [Fact]
    public void Create_WhenValidInput_ShouldCreateUser()
    {
        var user = User.Create(validEmail, validName, validPasswordHash, validRole);

        Assert.NotEqual(Guid.Empty, user.Id);
        Assert.Equal(validEmail, user.Email);
        Assert.Equal(validName, user.Name);
        Assert.Equal(validPasswordHash, user.PasswordHash);
        Assert.Equal(validRole, user.Role);
        Assert.True(user.IsActive);
    }

    [Fact]
    public void Create_WhenInvalidInput_ShouldThrowValidationException()
    {
        var email = string.Empty;
        var name = string.Empty;

        var exception = Assert.Throws<ValidationException>(() => User.Create(email, name, validPasswordHash, validRole));

        Assert.NotEmpty(exception.Errors!);
    }

    [Fact]
    public void Deactivate_SetIsActiveToFalse()
    {
        var user = User.Create(validEmail, validName, validPasswordHash, validRole);

        user.Deactivate();

        Assert.False(user.IsActive);
    }

    [Fact]
    public void Activate_SetIsActiveToTrue()
    {
        var user = User.Create(validEmail, validName, validPasswordHash, validRole);
        user.Deactivate();
        user.Activate();

        Assert.True(user.IsActive);
    }

}
