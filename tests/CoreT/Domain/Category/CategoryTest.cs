namespace CoreT.Domain.Category;

using Core.Domain.Category;
using Core.Domain.Exceptions;

public class CategoryTest
{
    [Fact]
    public void Create_WhenValidInput_ShouldCreateCategory()
    {
        var name = "Category";
        var description = "Some category";
    
        var category = Category.Create(name, description);

        Assert.Equal(name, category.Name);
        Assert.Equal(description, category.Description);
        Assert.True(category.IsActive); 
    }

    [Fact]
    public void Create_WhenInvalidInput_ShouldThrowValidationExceptin()
    {
        var name = string.Empty;
        var exception = Assert.Throws<ValidationException>(() => Category.Create(name));

        Assert.NotEmpty(exception.Errors!); 
    }

}