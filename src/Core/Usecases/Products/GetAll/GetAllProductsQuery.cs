namespace Core.Usecases.Products.GetAll;

public sealed record GetAllProductsQuery(bool? IsActive, Guid? CategoryId); 
