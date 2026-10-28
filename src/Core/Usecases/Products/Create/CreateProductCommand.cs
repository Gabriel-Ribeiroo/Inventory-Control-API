namespace Core.Usecases.Products.Create;

public sealed record CreateProductCommand(string Name, string Barcode, decimal Price, int MinimumStock, Guid CategoryId);
