using Core.Domain.User;

namespace Core.Usecases.Users;

public sealed record UserResponse(Guid Id, string Email, string Name, UserRole Role, bool IsActive)
{
    public static UserResponse FromUser(User user) => new(user.Id, user.Email, user.Name, user.Role, user.IsActive);
    
}
