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
        Assert.Equal(0, product.CurrentStock);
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
        Product product = AProduct();

        product.Deactivate();
        Assert.False(product.IsActive);
    }

    [Fact]
    public void Activate_SetIsActiveToTrue()
    {
        Product product = AProduct().Inactive();
        product.Activate();

        Assert.True(product.IsActive);
    }

    [Fact]
    public void AddStock_WhenPositiveQuantity_ShouldIncreaseCurrentStock()
    {
        Product product = AProduct().WithStock(10);

        product.AddStock(5);

        Assert.Equal(15, product.CurrentStock);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void AddStock_WhenQuantityNotPositive_ShouldThrowValidationException(int quantity)
    {
        Product product = AProduct().WithStock(10);

        Assert.Throws<ValidationException>(() => product.AddStock(quantity));
        Assert.Equal(10, product.CurrentStock);
    }

    [Fact]
    public void RemoveStock_WhenEnoughStock_ShouldDecreaseCurrentStock()
    {
        Product product = AProduct().WithStock(10);

        product.RemoveStock(4);

        Assert.Equal(6, product.CurrentStock);
    }

    [Fact]
    public void RemoveStock_WhenRemovingAllStock_ShouldLeaveZero()
    {
        Product product = AProduct().WithStock(10);

        product.RemoveStock(10);

        Assert.Equal(0, product.CurrentStock);
    }

    [Fact]
    public void RemoveStock_WhenInsufficientStock_ShouldThrowConflictException()
    {
        Product product = AProduct().WithStock(3);

        Assert.Throws<ConflictException>(() => product.RemoveStock(4));
        Assert.Equal(3, product.CurrentStock);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void RemoveStock_WhenQuantityNotPositive_ShouldThrowValidationException(int quantity)
    {
        Product product = AProduct().WithStock(10);

        Assert.Throws<ValidationException>(() => product.RemoveStock(quantity));
        Assert.Equal(10, product.CurrentStock);
    }

}