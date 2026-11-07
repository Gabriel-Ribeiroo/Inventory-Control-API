namespace Core.Usecases.Products.Activate;

using Core.Domain.Exceptions;
using Core.Out.Repositories;

public class ActivateProductUsecase(IProductRepository repo)
{
    public async Task ExecuteAsync(Guid id, CancellationToken ct)
    {
        var product = await repo.GetOneAsync(id, ct) ??
            throw new NotFoundException("Product not found");

        product.Activate();

        await repo.UpdateAsync(product, ct);
    }
}
