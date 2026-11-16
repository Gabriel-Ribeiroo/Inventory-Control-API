namespace Core.Usecases.SampleData;

using Core.Domain.Category;
using Core.Domain.Product;
using Core.Domain.Transaction;
using Core.Out;
using Core.Out.Repositories;

/// <summary>
/// Populates an empty database with demo categories, products and stock transactions.
/// Runs only when there are no categories yet, so restarting the API does not duplicate data.
/// </summary>
public sealed class SeedSampleDataUsecase(
    ICategoryRepository categoriesRepo,
    IProductRepository productsRepo,
    ITransactionRepository transactionsRepo,
    IUserRepository usersRepo,
    IUnitOfWork uow)
{

    private sealed record SampleMovement(TransactionType Type, int Quantity, string Description);

    private sealed record SampleProduct(
        string Name, string Barcode, decimal Price, int MinimumStock, params SampleMovement[] Movements);

    private sealed record SampleCategory(string Name, string Description, params SampleProduct[] Products);

    private static SampleMovement In(int quantity, string description) => new(TransactionType.Input, quantity, description);
    private static SampleMovement Out(int quantity, string description) => new(TransactionType.Output, quantity, description);

    // Some products end below their minimum stock on purpose, to feed the low stock report.
    private static readonly SampleCategory[] Data =
    [
        new("Periféricos", "Teclados, mouses e acessórios de uso diário.",
            new("Teclado Mecânico ABNT2", "7891000000014", 249.90m, 5,
                In(20, "Compra inicial do fornecedor."), Out(6, "Venda para o setor comercial.")),
            new("Mouse Sem Fio", "7891000000021", 89.90m, 10,
                In(15, "Compra inicial do fornecedor."), Out(9, "Reposição das estações de trabalho.")),
            new("Headset USB", "7891000000038", 179.00m, 4,
                In(8, "Compra inicial do fornecedor."))),

        new("Hardware", "Componentes internos para montagem e manutenção.",
            new("SSD NVMe 1TB", "7891000000045", 459.90m, 3,
                In(10, "Compra inicial do fornecedor."), Out(8, "Upgrade dos notebooks da equipe.")),
            new("Memória RAM DDR4 16GB", "7891000000052", 299.90m, 4,
                In(12, "Compra inicial do fornecedor."), Out(3, "Manutenção de desktops."))),

        new("Escritório", "Materiais de consumo do escritório.",
            new("Papel A4 500 folhas", "7891000000069", 29.90m, 20,
                In(50, "Compra mensal."), Out(35, "Consumo do mês.")),
            new("Caneta Esferográfica Azul (caixa com 50)", "7891000000076", 39.90m, 5,
                In(10, "Compra mensal."))),

        new("Redes", "Equipamentos e cabos de rede.",
            new("Roteador Wi-Fi 6", "7891000000083", 399.00m, 2),
            new("Cabo de Rede Cat6 5m", "7891000000090", 24.90m, 10,
                In(40, "Compra inicial do fornecedor."), Out(12, "Instalação da nova sala."))),
    ];

    public async Task ExecuteAsync(SeedSampleDataCommand command, CancellationToken ct)
    {
        var existingCategories = await categoriesRepo.GetAllAsync(ct);
        if (existingCategories.Count > 0) return;

        if (string.IsNullOrWhiteSpace(command.AdminEmail))
            throw new InvalidOperationException("Configure AdminSeed:Email para gerar os dados de exemplo.");

        var admin = await usersRepo.GetByEmailAsync(command.AdminEmail, ct)
            ?? throw new InvalidOperationException("Usuário administrador não encontrado para gerar os dados de exemplo.");

        foreach (var sampleCategory in Data)
        {
            var category = Category.Create(sampleCategory.Name, sampleCategory.Description);
            await categoriesRepo.CreateAsync(category, ct);

            foreach (var sampleProduct in sampleCategory.Products)
            {
                var product = Product.Create(
                    sampleProduct.Name, sampleProduct.Barcode, sampleProduct.Price, sampleProduct.MinimumStock, category.Id);

                await productsRepo.CreateAsync(product, ct);

                foreach (var movement in sampleProduct.Movements)
                {
                    var transaction = Transaction.Create(product.Id, admin.Id, movement.Type, movement.Quantity, movement.Description);

                    switch (transaction.Type)
                    {
                        case TransactionType.Input: product.AddStock(transaction.Quantity); break;
                        case TransactionType.Output: product.RemoveStock(transaction.Quantity); break;
                    }

                    transactionsRepo.RegisterCreate(transaction);
                }

                productsRepo.RegisterUpdate(product);
            }
        }

        await uow.CommitAsync(ct);
    }

}
