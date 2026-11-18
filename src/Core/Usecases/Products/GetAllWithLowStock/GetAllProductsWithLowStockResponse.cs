namespace Core.Usecases.Products.GetAllWithLowStock;

using Core.Domain.Product;

public sealed record GetAllProductsWithLowStockResponse(List<Product> Products); 