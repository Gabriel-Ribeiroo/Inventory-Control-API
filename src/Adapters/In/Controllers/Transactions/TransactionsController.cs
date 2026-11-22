namespace Adapters.In.Controllers.Transactions;

using Adapters.In.Controllers.Transactions.Dtos;
using Core.Domain.Transaction;
using Core.Usecases.Transactions.Create;
using Core.Usecases.Transactions.GetAll;
using Core.Usecases.Transactions.GetOne;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/transactions")]
public sealed class TransactionsController : ControllerBase
{

    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromServices] CreateTransactionUsecase usecase, [FromBody] CreateDTO dto, CancellationToken ct)
    {
        var userId = Guid.Parse(User.Identity!.Name!);
        var username = User.FindFirst("name")?.Value ?? string.Empty;

        var command = dto.ToCommand(userId, username);
        var result = await usecase.ExecuteAsync(command, ct);

        return CreatedAtAction(nameof(GetOneAsync), new { id = result.Transaction.Id }, result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync([FromServices] GetAllTransactionsUsecase usecase, [FromQuery] TransactionType? type, CancellationToken ct)
    {
        var result = await usecase.ExecuteAsync(new GetAllTransactionsQuery(type), ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetOneAsync([FromServices] GetOneTransactionUsecase usecase, [FromRoute] Guid id, CancellationToken ct)
    {
        var result = await usecase.ExecuteAsync(id, ct);
        return Ok(result);
    }

}
