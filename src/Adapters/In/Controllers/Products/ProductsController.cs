namespace Adapters.In.Controllers.Products;

using Adapters.In.Controllers.Products.Dtos;
using Core.Usecases.Products.Activate;
using Core.Usecases.Products.Create;
using Core.Usecases.Products.Deactivate;
using Core.Usecases.Products.GetAll;
using Core.Usecases.Products.GetAllWithLowStock;
using Core.Usecases.Products.GetOne;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/products")]
public sealed class ProductsController : ControllerBase
{

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateAsync([FromServices] CreateProductUsecase usecase, [FromBody] CreateDTO dto, CancellationToken ct) 
    {
        var command = dto.ToCommand();
        var result = await usecase.ExecuteAsync(command, ct);

        return CreatedAtAction(nameof(GetOneAsync), new { id = result.Product.Id }, result); 
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAllAsync(
        [FromServices] GetAllProductsUsecase usecase, 
        [FromQuery] bool? isActive, 
        [FromQuery] Guid? categoryId,
        CancellationToken ct
    )
    {
        var result = await usecase.ExecuteAsync(new GetAllProductsQuery(isActive, categoryId), ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetOneAsync([FromServices] GetOneProductUsecase usecase, [FromRoute] Guid id, CancellationToken ct)
    {
        var result = await usecase.ExecuteAsync(id, ct);
        return Ok(result);
    }

    [HttpGet("low-stock")]
    public async Task<IActionResult> GetAllWithLowStock([FromServices] GetAllProductsWithLowStockUsecase usecase, CancellationToken ct)
    {
        var result = await usecase.ExecuteAsync(ct);

        return Ok(result); 
    }

    [HttpPatch("{id:guid}/deactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeactivateAsync([FromServices] DeactivateProductUsecase usecase, [FromRoute] Guid id, CancellationToken ct)
    {
        await usecase.ExecuteAsync(id, ct);

        return NoContent(); 
    }

    [HttpPatch("{id:guid}/activate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ActivateAsync([FromServices] ActivateProductUsecase usecase, [FromRoute] Guid id, CancellationToken ct)
    {
        await usecase.ExecuteAsync(id, ct);

        return NoContent();
    }

}