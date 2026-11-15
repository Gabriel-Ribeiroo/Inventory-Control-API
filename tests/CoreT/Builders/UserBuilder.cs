namespace CoreT.Builders;

using Core.Domain.User;
using CoreT.Usecases.Users;

public sealed class UserBuilder
{

    public const string DefaultPassword = "Password123@";

    private static readonly FakePasswordHasher hasher = new();

    private string email = "user@email.com";
    private string name = "User";
    private string password = DefaultPassword;
    private UserRole role = UserRole.Operator;
    private bool active = true;

    public static UserBuilder AUser() => new();

    public UserBuilder WithEmail(string value) { email = value; return this; }
    public UserBuilder WithName(string value) { name = value; return this; }
    public UserBuilder WithPassword(string value) { password = value; return this; }
    public UserBuilder AsAdmin() { role = UserRole.Admin; return this; }
    public UserBuilder AsOperator() { role = UserRole.Operator; return this; }
    public UserBuilder Inactive() { active = false; return this; }

    public User Build()
    {
        var user = User.Create(email, name, hasher.Hash(password), role);

        if (!active)
            user.Deactivate();

        return user;
    }

    public static implicit operator User(UserBuilder builder) => builder.Build();

}
