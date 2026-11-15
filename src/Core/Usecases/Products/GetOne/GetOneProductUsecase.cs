namespace Core.Usecases.Products.GetOne;

using Core.Domain.Exceptions;
using Core.Out.Repositories;

public sealed class GetOneProductUsecase(IProductRepository repo)
{

    public async Task<GetOneProductResponse> ExecuteAsync(Guid id, CancellationToken ct)
    {
        var product = await repo.GetOneAsync(id, ct)
            ?? throw new NotFoundException("Produto não encontrado.");

        return new GetOneProductResponse(product); 
    }

}