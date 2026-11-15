using Core.Domain.Exceptions;
using Lib.Validators.TransactionValidator;

namespace Core.Domain.Transaction;

public sealed class Transaction
{
    public Guid Id { get; init; }
    public Guid ProductId { get; init; }
    public Guid UserId { get; init; }
    public TransactionType Type { get; init; }
    public string? Description { get; init; }
    public int Quantity { get; init; }
    public DateTime CreatedAt { get; init; }

    private Transaction(Guid id, Guid productId, Guid userId, TransactionType type, int quantity, string? description, DateTime createdAt)
    {
        Id = id;
        ProductId = productId;
        UserId = userId;
        Type = type;
        Description = description;
        Quantity = quantity;
        CreatedAt = createdAt;
    }   

    public static Transaction Create(Guid productId, Guid userId, TransactionType type, int quantity, string? description) 
    {
        
        var result = TransactionValidator.Validate(new TransactionValidatorInput(productId, quantity, description));

        var errors = new List<string>(result.Errors);

        if (!Enum.IsDefined(type))
            errors.Add("O tipo da movimentação deve ser entrada ou saída.");

        if (errors.Count > 0)
            throw new ValidationException(errors: errors);

        return new Transaction(Guid.CreateVersion7(), productId, userId, type, quantity, description, DateTime.UtcNow); 
    }

}