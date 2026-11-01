namespace Adapters.In.Controllers.Categories.Dtos;

using Core.Usecases.Categories.Create;
using System.ComponentModel.DataAnnotations;

public sealed record CreateDTO
{

    [Required]
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }

    public CreateCategoryCommand ToCommand() => new(Name, Description); 

}