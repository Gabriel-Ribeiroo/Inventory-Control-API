namespace Core.Usecases.Products.GetAllWithLowStock;

using Core.Out.Repositories;

public sealed class GetAllProductsWithLowStockUsecase(IProductRepository repo)
{

    public async Task<GetAllProductsWithLowStockResponse> ExecuteAsync(CancellationToken ct)
    {
        var products = await repo.GetAllWithLowStockAsync(ct);

        return new GetAllProductsWithLowStockResponse(products); 
    } 

}