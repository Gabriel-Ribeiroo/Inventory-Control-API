using Core.Usecases.Users.Login;
using System.ComponentModel.DataAnnotations;

namespace Adapters.In.Controllers.Users.Dtos;

public sealed record LoginDTO
{
    [Required]
    public string Email { get; init; } = string.Empty;

    [Required]
    public string Password { get; init; } = string.Empty;

    public LoginCommand ToCommand() => new(Email, Password); 
        
}
