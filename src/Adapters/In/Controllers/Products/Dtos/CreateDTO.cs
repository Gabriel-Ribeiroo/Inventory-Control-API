using Core.Usecases.Products.Create;
using System.ComponentModel.DataAnnotations;

namespace Adapters.In.Controllers.Products.Dtos;

public sealed record CreateDTO
{
    [Required]
    public string Name { get; init; } = string.Empty;

    [Required]
    public string Barcode { get; init; } = string.Empty;

    [Required]
    public decimal Price { get; init; }

    [Required]
    public int MinimumStock { get; init; }

    [Required]
    public Guid CategoryId { get; init; }

    public CreateProductCommand ToCommand() => new(
        Name: Name,
        Barcode: Barcode,
        Price: Price,
        MinimumStock: MinimumStock,
        CategoryId: CategoryId
    );
   
}