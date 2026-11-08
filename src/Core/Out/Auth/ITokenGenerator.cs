namespace Core.Out.Auth;

using Core.Domain.User;

public sealed record AccessToken(string Token, DateTime ExpiresAt); 

public interface ITokenGenerator
{
    AccessToken Generate(User user);
}
