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

    public static ProductBuilder AProduct() => new();

    public ProductBuilder WithName(string value) { name = value; return this; }
    public ProductBuilder WithBarcode(string value) { barcode = value; return this; }
    public ProductBuilder WithPrice(decimal value) { price = value; return this; }
    public ProductBuilder WithMinimumStock(int value) { minimumStock = value; return this; }
    public ProductBuilder WithCategory(Guid value) { categoryId = value; return this; }
    public ProductBuilder Inactive() { active = false; return this; }

    public Product Build()
    {
        var product = Product.Create(name, barcode, price, minimumStock, categoryId);

        if (!active)
            product.Deactivate();

        return product;
    }

    public static implicit operator Product(ProductBuilder builder) => builder.Build();

}
