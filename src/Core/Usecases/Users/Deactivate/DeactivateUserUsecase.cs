namespace Core.Usecases.Users.Deactivate;

using Core.Domain.Exceptions;
using Core.Out.Repositories;

public sealed class DeactivateUserUsecase(IUserRepository repo)
{

    public async Task ExecuteAsync(Guid id, Guid requesterId, CancellationToken ct)
    {
        if (id == requesterId)
            throw new ConflictException("You cannot deactivate your own user");

        var user = await repo.GetOneByIdAsync(id, ct) ??
            throw new NotFoundException("User not found");

        if (!user.IsActive) return;

        user.Deactivate();

        await repo.UpdateAsync(user, ct);
    }

}
