using Core.Out.Repositories;

namespace Core.Usecases.Categories.GetAll;

public sealed class GetAllCategoriesUsecase(ICategoryRepository repo)
{

    public async Task<GetAllCategoriesResponse> ExecuteAsync(GetAllCategoriesQuery query, CancellationToken ct)
    {
        var categories = await repo.GetAllAsync(query.IsActive, ct);
        return new GetAllCategoriesResponse(categories);
    }

}
