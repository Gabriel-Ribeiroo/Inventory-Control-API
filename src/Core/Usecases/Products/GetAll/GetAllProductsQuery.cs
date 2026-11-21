namespace Core.Usecases.Products.GetAll;

public sealed record GetAllProductsQuery(bool? IsActive, bool? LowStock, Guid? CategoryId);
