namespace Adapters.In.Controllers.Categories;

using Adapters.In.Controllers.Categories.Dtos;
using Core.Usecases.Categories.Activate;
using Core.Usecases.Categories.Create;
using Core.Usecases.Categories.Deactivate;
using Core.Usecases.Categories.GetAll;
using Core.Usecases.Categories.GetOne;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("/api/categories")]
public sealed class CategoryController : ControllerBase 
{

    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromServices] CreateCategoryUsecase usecase, [FromBody] CreateDTO dto, CancellationToken ct) 
    {
        var command = dto.ToCommand();
        var category = await usecase.ExecuteAsync(command, ct);

        return Ok(category); 
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync([FromServices] GetAllCategoriesUsecase usecase, CancellationToken ct) 
    {
        var categories = await usecase.ExecuteAsync(ct);

        return Ok(categories); 
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetOneAsync([FromServices] GetOneCategoryUsecase usecase, [FromRoute] Guid id, CancellationToken ct)
    {
        var category = await usecase.ExecuteAsync(id, ct);

        return Ok(category); 
    }

    [HttpPatch("{id:guid}/deactivate")]
    public async Task<IActionResult> DeactivateAsync([FromServices] DeactivateCategoryUsecase usecase, [FromRoute] Guid id, CancellationToken ct)
    {
        await usecase.ExecuteAsync(id, ct);

        return NoContent();
    }

    [HttpPatch("{id:guid}/activate")]
    public async Task<IActionResult> ActivateAsync([FromServices] ActivateCategoryUsecase usecase, [FromRoute] Guid id, CancellationToken ct)
    {
        await usecase.ExecuteAsync(id, ct);

        return NoContent();
    }

}