namespace Core.Out.Repositories;

using Core.Domain.User;

public interface IUserRepository
{
    Task<User> CreateAsync(User user, CancellationToken ct);
    Task<User?> GetOneByIdAsync(Guid id, CancellationToken ct);  
    Task<User?> GetByEmailAsync(string email, CancellationToken ct); 
    Task<bool> AnyWithRoleAsync(UserRole role, CancellationToken ct);
    Task UpdateAsync(User user, CancellationToken ct); 
}