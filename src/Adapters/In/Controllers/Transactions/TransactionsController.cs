namespace Adapters.In.Controllers.Transactions;

using Adapters.In.Controllers.Transactions.Dtos;
using Core.Usecases.Transactions.Create;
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

        return Ok(result);
    }

}
