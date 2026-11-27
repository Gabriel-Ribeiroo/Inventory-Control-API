namespace Core.Usecases.Categories.Create;

using Core.Domain.Category;
using Core.Domain.Exceptions;
using Core.Out.Repositories;

public sealed class CreateCategoryUsecase(ICategoryRepository repo)
{

    public async Task<CreateCategoryResponse> ExecuteAsync(CreateCategoryCommand command, CancellationToken ct)
    {
        var category = Category.Create(command.Name, command.Description);

        if (await repo.ExistsByNameAsync(category.Name, ct))
            throw new ConflictException("Já existe uma categoria com este nome.");

        await repo.CreateAsync(category, ct);

        return new CreateCategoryResponse(category);  
    }

}