namespace Adapters.Out.Db.Repositories;

using Core.Domain.User;
using Core.Out.Repositories;
using Microsoft.EntityFrameworkCore;

public class UserRepository(AppDbContext db) : IUserRepository
{

    public async Task<User> CreateAsync(User user, CancellationToken ct)
    {
        db.Users.Add(user);
        await db.SaveChangesAsync(ct);

        return user; 
    }

    public async Task<User?> GetOneByIdAsync(Guid id, CancellationToken ct)
    {
        var user = await db.Users.FindAsync([id], ct);
        return user; 
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email, ct);
        return user; 
    }

    public async Task<bool> AnyWithRoleAsync(UserRole role, CancellationToken ct)
    {
        return await db.Users.AnyAsync(u => u.Role == role, ct); 
    }

    public async Task UpdateAsync(User user, CancellationToken ct)
    {
        await db.SaveChangesAsync(ct); 
    }

}
