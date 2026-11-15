using Core.Domain.Transaction;
using Core.Usecases.Transactions.Create;
using System.ComponentModel.DataAnnotations;

namespace Adapters.In.Controllers.Transactions.Dtos;

public sealed record CreateDTO
{
    [Required]
    public Guid? ProductId { get; init; }

    [Required]
    public TransactionType? Type { get; init; }

    [Required]
    public int? Quantity { get; init; }

    public string? Description { get; init; }

    public CreateTransactionCommand ToCommand(Guid userId, string username) => new(
        ProductId: ProductId!.Value,
        UserId: userId,
        Username: username,
        Type: Type!.Value,
        Quantity: Quantity!.Value,
        Description: Description
    );

}
