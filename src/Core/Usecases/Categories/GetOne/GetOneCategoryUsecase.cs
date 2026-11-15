namespace Core.Usecases.Categories.GetOne;

using Core.Domain.Exceptions;
using Core.Out.Repositories;

public sealed class GetOneCategoryUsecase(ICategoryRepository repo)
{

    public async Task<GetOneCategoryResponse> ExecuteAsync(Guid id, CancellationToken ct)
    {
        var category = await repo.GetOneAsync(id, ct) ?? 
            throw new NotFoundException("Categoria não encontrada.");

        return new GetOneCategoryResponse(category); 
    }

}