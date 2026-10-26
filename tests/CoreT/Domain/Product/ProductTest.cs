namespace CoreT.Domain.Product;

using Core.Domain.Product; 
using Core.Domain.Exceptions;

public class ProductTest
{

    [Fact]
    public void Create_WhenValidInput_ShouldCreateProduct()
    {
        var name = "Product";
        var barcode = "1234567890128";
        var price = 10.99m;
        var minimumStock = 5;
        var categoryId = Guid.NewGuid();
        var product = Product.Create(name, barcode, price, minimumStock, categoryId);

        Assert.Equal(name, product.Name);
        Assert.Equal(barcode, product.Barcode);
        Assert.Equal(price, product.Price);
        Assert.Equal(minimumStock, product.MinimumStock);
        Assert.Equal(categoryId, product.CategoryId);
        Assert.True(product.IsActive); 
    }

    [Fact]
    public void Create_WhenInvalidInput_ShouldThrowValidationException()
    {
        var name = "";
        var barcode = ""; 
        var price = 0m;
        var minimumStock = 0;
        var categoryId = Guid.NewGuid();

        var exception = Assert.Throws<ValidationException>(() => Product.Create(name, barcode, price, minimumStock, categoryId));

        Assert.NotEmpty(exception.Errors!);
    }
}
