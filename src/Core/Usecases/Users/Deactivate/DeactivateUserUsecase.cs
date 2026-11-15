namespace Core.Usecases.Users.Deactivate;

using Core.Domain.Exceptions;
using Core.Out.Repositories;

public sealed class DeactivateUserUsecase(IUserRepository repo)
{

    public async Task ExecuteAsync(Guid id, Guid requesterId, CancellationToken ct)
    {
        if (id == requesterId)
            throw new ConflictException("Você não pode desativar o seu próprio usuário.");

        var user = await repo.GetOneByIdAsync(id, ct) ??
            throw new NotFoundException("Usuário não encontrado.");

        if (!user.IsActive) return;

        user.Deactivate();

        await repo.UpdateAsync(user, ct);
    }

}
