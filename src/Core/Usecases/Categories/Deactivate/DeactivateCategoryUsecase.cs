namespace Core.Usecases.Categories.Deactivate;

using Core.Domain.Exceptions;
using Core.Out.Repositories;

public class DeactivateCategoryUsecase(ICategoryRepository repo)
{

    public async Task ExecuteAsync(Guid id, CancellationToken ct)
    {
        var category = await repo.GetOneAsync(id, ct) ?? 
            throw new NotFoundException("Categoria não encontrada.");

        category.Deactivate(); 

        await repo.UpdateAsync(category, ct);
    }

}
