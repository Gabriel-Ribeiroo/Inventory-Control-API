namespace Core.Usecases.Products.GetAll;

using Core.Domain.Product;

public sealed record GetAllProductsResponse(List<Product> Products);
