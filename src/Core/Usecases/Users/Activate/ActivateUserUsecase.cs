namespace Core.Usecases.Users.Activate;

using Core.Domain.Exceptions;
using Core.Out.Repositories;

public sealed class ActivateUserUsecase(IUserRepository repo)
{

    public async Task ExecuteAsync(Guid id, CancellationToken ct)
    {
        var user = await repo.GetOneByIdAsync(id, ct) ??
            throw new NotFoundException("User not found");

        if (user.IsActive) return; 

        user.Activate();

        await repo.UpdateAsync(user, ct);
    }

}
