namespace Core.Usecases.Categories.Create;

using Core.Domain.Category;
using Core.Out.Repositories;

public sealed class CreateCategoryUsecase(ICategoryRepository repo)
{

    public async Task<CreateCategoryResponse> ExecuteAsync(CreateCategoryCommand command, CancellationToken ct)
    {
        var category = Category.Create(command.Name, command.Description);
        await repo.CreateAsync(category, ct);

        return new CreateCategoryResponse(category);  
    }

}