using Core.Out.Repositories;

namespace Core.Usecases.Categories.GetAll;

public sealed class GetAllCategoriesUsecase(ICategoryRepository repo)
{

    public async Task<GetAllCategoriesResponse> ExecuteAsync(CancellationToken ct)
    {
        var categories = await repo.GetAllAsync(ct);
        return new GetAllCategoriesResponse(categories);
    }

}
