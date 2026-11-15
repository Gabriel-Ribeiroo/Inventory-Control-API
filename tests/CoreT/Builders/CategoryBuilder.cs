namespace CoreT.Builders;

using Core.Domain.Category;

public sealed class CategoryBuilder
{

    private string name = "Category";
    private string? description;
    private bool active = true;

    public static CategoryBuilder ACategory() => new();

    public CategoryBuilder WithName(string value) { name = value; return this; }
    public CategoryBuilder WithDescription(string? value) { description = value; return this; }
    public CategoryBuilder Inactive() { active = false; return this; }

    public Category Build()
    {
        var category = Category.Create(name, description);

        if (!active)
            category.Deactivate();

        return category;
    }

    public static implicit operator Category(CategoryBuilder builder) => builder.Build();

}
