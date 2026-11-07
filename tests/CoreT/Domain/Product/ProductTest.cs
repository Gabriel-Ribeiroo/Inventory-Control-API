namespace CoreT.Domain.Product;

using Core.Domain.Product; 
using Core.Domain.Exceptions;

public class ProductTest
{
    public readonly string validName = "Product";
    public readonly string validBarcode = "1234567890128";
    public readonly decimal validPrice = 10.99m;
    public readonly int validMinimumStock = 5;
    public readonly Guid validCategoryId = Guid.NewGuid();

    [Fact]
    public void Create_WhenValidInput_ShouldCreateProduct()
    {
        var product = Product.Create(validName, validBarcode, validPrice, validMinimumStock, validCategoryId);

        Assert.Equal(validName, product.Name);
        Assert.Equal(validBarcode, product.Barcode);
        Assert.Equal(validPrice, product.Price);
        Assert.Equal(validMinimumStock, product.MinimumStock);
        Assert.Equal(validCategoryId, product.CategoryId);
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

    [Fact]
    public void Deactivate_SetIsActiveToFalse()
    {
        var product = Product.Create(validName, validBarcode, validPrice, validMinimumStock, validCategoryId);

        product.Deactivate();
        Assert.False(product.IsActive);
    }

    [Fact]
    public void Activate_SetIsActiveToTrue()
    {
        var product = Product.Create(validName, validBarcode, validPrice, validMinimumStock, validCategoryId);
        product.Deactivate();
        product.Activate();

        Assert.True(product.IsActive);
    }

}