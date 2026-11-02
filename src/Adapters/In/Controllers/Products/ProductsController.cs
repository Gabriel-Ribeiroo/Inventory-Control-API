namespace Adapters.In.Controllers.Products;

using Adapters.In.Controllers.Products.Dtos;
using Core.Usecases.Products.Create;
using Core.Usecases.Products.GetAll;
using Core.Usecases.Products.GetOne;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/products")]
public sealed class ProductsController : ControllerBase
{

    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromServices] CreateProductUsecase usecase, [FromBody] CreateDTO dto, CancellationToken ct) 
    {
        var command = dto.ToCommand();
        var result = await usecase.ExecuteAsync(command, ct);

        return Ok(result); 
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync([FromServices] GetAllProductsUsecase usecase, CancellationToken ct)
    {
        var result = await usecase.ExecuteAsync(ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetOneAsync([FromServices] GetOneProductUsecase usecase, [FromRoute] Guid id, CancellationToken ct)
    {
        var result = await usecase.ExecuteAsync(id, ct);
        return Ok(result);
    }

}