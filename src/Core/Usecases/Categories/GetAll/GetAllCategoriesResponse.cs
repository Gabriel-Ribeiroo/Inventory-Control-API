namespace Core.Usecases.Categories.GetAll;

using Core.Domain.Category;

public sealed record GetAllCategoriesResponse(List<Category> Categories) {}