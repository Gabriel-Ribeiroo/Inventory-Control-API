namespace CoreT.Domain.Transaction;

using Core.Domain.Transaction;
using Core.Domain.Exceptions;

public class TransactionTest
{
    private readonly Guid validProductId = Guid.NewGuid();
    private readonly Guid validUserId = Guid.NewGuid();
    private readonly TransactionType validType = TransactionType.Input;
    private readonly int validQuantity = 10;
    private readonly string validDescription = "Some transaction";

    [Fact]
    public void Create_WhenValidInput_ShouldCreateTransaction()
    {
        var before = DateTime.UtcNow;

        var transaction = Transaction.Create(validProductId, validUserId, validType, validQuantity, validDescription);

        Assert.NotEqual(Guid.Empty, transaction.Id);
        Assert.Equal(validProductId, transaction.ProductId);
        Assert.Equal(validUserId, transaction.UserId);
        Assert.Equal(validType, transaction.Type);
        Assert.Equal(validQuantity, transaction.Quantity);
        Assert.Equal(validDescription, transaction.Description);
        Assert.InRange(transaction.CreatedAt, before, DateTime.UtcNow);
    }

    [Theory]
    [InlineData(TransactionType.Input)]
    [InlineData(TransactionType.Output)]
    public void Create_WhenValidType_ShouldCreateTransactionWithType(TransactionType type)
    {
        var transaction = Transaction.Create(validProductId, validUserId, type, validQuantity, validDescription);

        Assert.Equal(type, transaction.Type);
    }

    [Fact]
    public void Create_WhenDescriptionIsNull_ShouldCreateTransaction()
    {
        var transaction = Transaction.Create(validProductId, validUserId, validType, validQuantity, null);

        Assert.Null(transaction.Description);
    }

    [Fact]
    public void Create_WhenInvalidInput_ShouldThrowValidationException()
    {
        var productId = Guid.Empty;
        var quantity = 0;

        var exception = Assert.Throws<ValidationException>(() => Transaction.Create(productId, validUserId, validType, quantity, validDescription));

        Assert.NotEmpty(exception.Errors!);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    public void Create_WhenTypeNotDefined_ShouldThrowValidationException(int type)
    {
        var exception = Assert.Throws<ValidationException>(() => Transaction.Create(validProductId, validUserId, (TransactionType)type, validQuantity, validDescription));

        Assert.Contains("O tipo da movimentação deve ser entrada ou saída.", exception.Errors!);
    }

}
