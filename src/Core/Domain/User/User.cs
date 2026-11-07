namespace Core.Domain.User;

using Core.Domain.Exceptions;
using Lib.Validators.UserValidator;

public class User
{

    public Guid Id { get; init; }
    public string Email { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string PasswordHash { get; init; } = string.Empty;
    public UserRole Role { get; init; }
    public bool IsActive { get; private set; }

    private User(Guid id, string email, string name, string passwordHash, UserRole role, bool isActive)
    {
        Id = id;
        Email = email;
        Name = name;
        PasswordHash = passwordHash;
        Role = role;
        IsActive = isActive;
    }

    public static User Create(string email, string name, string passwordHash, UserRole role)
    {
        var result = UserValidator.Validate(new UserValidatorInput(name, email));

        if (!result.IsValid)
            throw new ValidationException(errors: result.Errors);

        return new(Guid.CreateVersion7(), email, name, passwordHash, role, true); 
    } 

    public void Deactivate() => IsActive = false; 
    public void Activate() => IsActive = true;
}