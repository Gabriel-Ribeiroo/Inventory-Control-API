namespace CoreT.Usecases.Users;

using Core.Domain.User;
using Core.Out.Auth;

public sealed class FakeTokenGenerator : ITokenGenerator
{
    public User? LastUser;

    public static readonly string Token = "token";
    public static readonly DateTime ExpiresAt = new(2030, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public AccessToken Generate(User user)
    {
        LastUser = user;
        return new AccessToken(Token, ExpiresAt); 
    }

}