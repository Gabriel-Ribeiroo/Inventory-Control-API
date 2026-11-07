namespace Core.Usecases.Products.Deactivate;

using Core.Domain.Exceptions;
using Core.Out.Repositories;

public class DeactivateProductUsecase(IProductRepository repo)
{

    public async Task ExecuteAsync(Guid id, CancellationToken ct)
    {
        var product = await repo.GetOneAsync(id, ct) ?? 
            throw new NotFoundException("Product not found");

        product.Deactivate();

        await repo.UpdateAsync(product, ct); 
    }

}
