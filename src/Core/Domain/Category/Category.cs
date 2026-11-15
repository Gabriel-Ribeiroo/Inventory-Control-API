namespace Core.Domain.Category;

using Core.Domain.Exceptions;
using Lib.Validators.CategoryValidator;

public class Category {
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; } = string.Empty; 
    public bool IsActive { get; private set; }

    private Category(Guid id, string name, string? description, bool isActive)
    {
        Id = id;
        Name = name;
        Description = description;
        IsActive = isActive;    
    }

    public static Category Create(string? name, string? description = null)
    {
        var result = CategoryValidator.Validate(new CategoryValidatorInput(name, description));
        
        if (!result.IsValid)
            throw new ValidationException(errors: result.Errors);

        return new Category(Guid.CreateVersion7(), name!, description, true); 
    }

    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;    
}