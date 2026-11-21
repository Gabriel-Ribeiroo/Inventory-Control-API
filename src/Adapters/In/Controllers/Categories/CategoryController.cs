namespace Adapters.In.Controllers.Categories;

using Adapters.In.Controllers.Categories.Dtos;
using Core.Usecases.Categories.Activate;
using Core.Usecases.Categories.Create;
using Core.Usecases.Categories.Deactivate;
using Core.Usecases.Categories.GetAll;
using Core.Usecases.Categories.GetOne;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("/api/categories")]
public sealed class CategoryController : ControllerBase 
{

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateAsync([FromServices] CreateCategoryUsecase usecase, [FromBody] CreateDTO dto, CancellationToken ct) 
    {
        var command = dto.ToCommand();
        var result = await usecase.ExecuteAsync(command, ct);

        return CreatedAtAction(nameof(GetOneAsync), new { id = result.Category.Id }, result); 
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync([FromServices] GetAllCategoriesUsecase usecase, [FromQuery] bool? isActive, CancellationToken ct) 
    {
        var result = await usecase.ExecuteAsync(new GetAllCategoriesQuery(isActive), ct);

        return Ok(result); 
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetOneAsync([FromServices] GetOneCategoryUsecase usecase, [FromRoute] Guid id, CancellationToken ct)
    {
        var result = await usecase.ExecuteAsync(id, ct);

        return Ok(result); 
    }

    [HttpPatch("{id:guid}/deactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeactivateAsync([FromServices] DeactivateCategoryUsecase usecase, [FromRoute] Guid id, CancellationToken ct)
    {
        await usecase.ExecuteAsync(id, ct);

        return NoContent();
    }

    [HttpPatch("{id:guid}/activate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ActivateAsync([FromServices] ActivateCategoryUsecase usecase, [FromRoute] Guid id, CancellationToken ct)
    {
        await usecase.ExecuteAsync(id, ct);

        return NoContent();
    }

}