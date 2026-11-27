namespace Core.Usecases.Products.Create;

using Core.Domain.Exceptions;
using Core.Domain.Product;
using Core.Out.Repositories;

public sealed class CreateProductUsecase(IProductRepository repo)
{

    public async Task<CreateProductResponse> ExecuteAsync(CreateProductCommand command, CancellationToken ct)
    {
        var product = Product.Create(command.Name, command.Barcode, command.Price, command.MinimumStock, command.CategoryId);

        if (await repo.ExistsByBarcodeAsync(product.Barcode, ct))
            throw new ConflictException("Já existe um produto com este código de barras.");

        await repo.CreateAsync(product, ct);

        return new CreateProductResponse(product); 
    }

}
