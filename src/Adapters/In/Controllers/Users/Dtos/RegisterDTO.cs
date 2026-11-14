using Core.Usecases.Users.Register;
using System.ComponentModel.DataAnnotations;

namespace Adapters.In.Controllers.Users.Dtos;

public sealed record RegisterDTO {

    [Required]
    public string Email { get; init; } = string.Empty;

    [Required]
    public string Password { get; init; } = string.Empty;

    [Required]
    public string Name { get; init; } = string.Empty;

    public RegisterCommand ToCommand() => new(Email, Password, Name); 

}