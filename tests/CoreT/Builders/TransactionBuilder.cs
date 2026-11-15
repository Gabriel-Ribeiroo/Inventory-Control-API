namespace CoreT.Builders;

using Core.Domain.Product;
using Core.Domain.Transaction;

public sealed class TransactionBuilder
{

    private Guid productId = Guid.CreateVersion7();
    private Guid userId = Guid.CreateVersion7();
    private TransactionType type = TransactionType.Input;
    private int quantity = 1;
    private string? description = null;

    public static TransactionBuilder ATransaction() => new();

    public TransactionBuilder ForProduct(Guid value) { productId = value; return this; }
    public TransactionBuilder ForProduct(Product value) { productId = value.Id; return this; }
    public TransactionBuilder ByUser(Guid value) { userId = value; return this; }
    public TransactionBuilder AsInput() { type = TransactionType.Input; return this; }
    public TransactionBuilder AsOutput() { type = TransactionType.Output; return this; }
    public TransactionBuilder WithType(TransactionType value) { type = value; return this; }
    public TransactionBuilder WithQuantity(int value) { quantity = value; return this; }
    public TransactionBuilder WithDescription(string? value) { description = value; return this; }

    public Transaction Build() => Transaction.Create(productId, userId, type, quantity, description);

    public static implicit operator Transaction(TransactionBuilder builder) => builder.Build();

}