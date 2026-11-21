using Core.Out.Repositories;

namespace Core.Usecases.Products.GetAll;

public sealed class GetAllProductsUsecase(IProductRepository repo)
{

    public async Task<GetAllProductsResponse> ExecuteAsync(GetAllProductsQuery query, CancellationToken ct)
    {
        var products = await repo.GetAllAsync(query.IsActive, query.LowStock, query.CategoryId, ct);

        return new GetAllProductsResponse(products); 
    }

}
