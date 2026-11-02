using Core.Out.Repositories;

namespace Core.Usecases.Products.GetAll;

public sealed class GetAllProductsUsecase(IProductRepository repo)
{

    public async Task<GetAllProductsResponse> ExecuteAsync(CancellationToken ct)
    {
        var products = await repo.GetAllAsync(ct);

        return new GetAllProductsResponse(products); 
    }

}
