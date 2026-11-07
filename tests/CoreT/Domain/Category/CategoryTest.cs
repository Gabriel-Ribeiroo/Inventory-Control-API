namespace CoreT.Domain.Category;

using Core.Domain.Category;
using Core.Domain.Exceptions;

public class CategoryTest
{
    private readonly string name = "Category";  
    private readonly string description = "Some category";  


    [Fact]
    public void Create_WhenValidInput_ShouldCreateCategory()
    {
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

    [Fact]
    public void Deactivate_SetIsActiveToFalse()
    {
        var category = Category.Create(name, description);
        category.Deactivate();

        Assert.False(category.IsActive);     
    }

    [Fact]
    public void Activate_SetIsActiveToTrue()
    {
        var category = Category.Create(name, description);
        category.Deactivate();
        category.Activate();

        Assert.True(category.IsActive);
    }   

}