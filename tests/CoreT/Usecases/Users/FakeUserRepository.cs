namespace CoreT.Usecases.Users;

using Core.Domain.User;
using Core.Out.Repositories;

public class FakeUserRepository : IUserRepository 
{
    public List<User> Items { get; } = [];
    public List<CancellationToken> ReceivedTokens { get; private set; } = [];

    public User? LastUpdated { get; private set; }
    public bool WasActiveOnUpdate { get; private set; }

    public Task<User> CreateAsync(User user, CancellationToken ct)
    {
        BeforeEach(ct);

        Items.Add(user);
        return Task.FromResult(user);
    }   

    public Task<User?> GetOneByIdAsync(Guid id, CancellationToken ct)
    {
        BeforeEach(ct);

        var user = Items.FirstOrDefault(u => u.Id == id);
        return Task.FromResult(user);
    }

    public Task<User?> GetByEmailAsync(string email, CancellationToken ct)
    {
        BeforeEach(ct);

        var user = Items.FirstOrDefault(u => u.Email == email);
        return Task.FromResult(user); 
    }

    public Task<bool> AnyWithRoleAsync(UserRole role, CancellationToken ct)
    {
        BeforeEach(ct);

        var result = Items.Any(u => u.Role == role);
        return Task.FromResult(result);
    }

    public Task UpdateAsync(User user, CancellationToken ct)
    {
        BeforeEach(ct);

        var userIndex = Items.FindIndex(u => u.Id == user.Id);

        WasActiveOnUpdate = user.IsActive;
        LastUpdated = user;
        Items[userIndex] = user;

        return Task.CompletedTask;
    }

    private void BeforeEach(CancellationToken ct)
    {
        ReceivedTokens.Add(ct);
    }

    public void WithItems(params User[] items)
    {
        Items.AddRange(items); 
    }
}
