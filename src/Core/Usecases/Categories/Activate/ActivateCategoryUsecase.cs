namespace Core.Usecases.Categories.Activate;

using Core.Domain.Exceptions;
using Core.Out.Repositories;

public class ActivateCategoryUsecase(ICategoryRepository repo)
{
    public async Task ExecuteAsync(Guid id, CancellationToken ct)
    {
        var category = await repo.GetOneAsync(id, ct) ??
            throw new NotFoundException("Categoria não encontrada.");

        category.Activate();

        await repo.UpdateAsync(category, ct);   
    }
}