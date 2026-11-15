namespace Core.Domain.Product;

using Core.Domain.Category;
using Core.Domain.Exceptions;
using Lib.Validators.ProductValidator;

public class Product
{

    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Barcode { get; init; } = string.Empty; 
    public decimal Price { get; init; }
    public int MinimumStock { get; init; }
    public int CurrentStock { get; private set; }
    public bool IsActive { get; private set; }
    public Guid CategoryId { get; init; }

    private Product(Guid id, string name, string barcode, decimal price, int minimumStock, int currentStock, bool isActive, Guid categoryId)
    {
        Id = id;
        Name = name;
        Barcode = barcode;
        Price = price;
        MinimumStock = minimumStock;
        CurrentStock = currentStock;
        IsActive = isActive;
        CategoryId = categoryId;
    }

    public static Product Create(string? name, string? barcode, decimal price, int minimumStock, Guid categoryId)
    {
        var result = ProductValidator.Validate(new ProductValidatorInput(
            Name: name, 
            Barcode: barcode, 
            Price: price, 
            MinimumStock: minimumStock,
            CategoryId: categoryId  
        ));

        if (!result.IsValid)
            throw new ValidationException(errors: result.Errors);

        return new Product(Guid.CreateVersion7(), name!, barcode!, price, minimumStock, 0, true, categoryId);        
    }

    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;

    public void AddStock(int quantity)
    {
        EnsurePositive(quantity);
        CurrentStock += quantity;
    }

    public void RemoveStock(int quantity)
    {
        EnsurePositive(quantity);

        if (quantity > CurrentStock)
            throw new ConflictException($"Estoque insuficiente: solicitado {quantity}, disponível {CurrentStock}.");

        CurrentStock -= quantity;
    }

    private static void EnsurePositive(int quantity)
    {
        if (quantity <= 0)
            throw new ValidationException(errors: ["A quantidade deve ser maior que zero."]);
    }

}
