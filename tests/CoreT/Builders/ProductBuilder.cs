namespace CoreT.Builders;

using Core.Domain.Product;

public sealed class ProductBuilder
{

    private string name = "Product";
    private string barcode = "7891234567895";
    private decimal price = 10.00m;
    private int minimumStock = 5;
    private Guid categoryId = Guid.CreateVersion7();
    private bool active = true;
    private int currentStock = 0;

    public static ProductBuilder AProduct() => new();

    public ProductBuilder WithName(string value) { name = value; return this; }
    public ProductBuilder WithBarcode(string value) { barcode = value; return this; }
    public ProductBuilder WithPrice(decimal value) { price = value; return this; }
    public ProductBuilder WithMinimumStock(int value) { minimumStock = value; return this; }
    public ProductBuilder WithCategory(Guid value) { categoryId = value; return this; }
    public ProductBuilder Inactive() { active = false; return this; }
    public ProductBuilder WithStock(int value) { currentStock = value; return this; }

    public Product Build()
    {
        var product = Product.Create(name, barcode, price, minimumStock, categoryId);

        if (currentStock > 0)
            product.AddStock(currentStock);

        if (!active)
            product.Deactivate();

        return product;
    }

    public static implicit operator Product(ProductBuilder builder) => builder.Build();

}
