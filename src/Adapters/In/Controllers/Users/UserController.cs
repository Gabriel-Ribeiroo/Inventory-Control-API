namespace Adapters.In.Controllers.Users;

using Adapters.In.Controllers.Users.Dtos;
using Core.Usecases.Users.Activate;
using Core.Usecases.Users.Deactivate;
using Core.Usecases.Users.Login;
using Core.Usecases.Users.Register;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("/api/users")]
public sealed class UserController : ControllerBase
{

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> LoginAsync([FromServices] LoginUsecase usecase, [FromBody] LoginDTO dto, CancellationToken ct)
    {
        var result = await usecase.ExecuteAsync(dto.ToCommand(), ct);

        return Ok(result);
    }

    [HttpPost("register")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> RegisterAsync([FromServices] RegisterUsecase usecase, [FromBody] RegisterDTO dto, CancellationToken ct)
    {
        var result = await usecase.ExecuteAsync(dto.ToCommand(), ct);

        // No GET /api/users/{id} endpoint exists yet, so there is no URL to send in the Location header
        return Created((string?)null, result);
    }

    [HttpPatch("{id:guid}/activate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ActivateAsync([FromServices] ActivateUserUsecase usecase, [FromRoute] Guid id, CancellationToken ct)
    {
        await usecase.ExecuteAsync(id, ct);
        return NoContent();
    }

    [HttpPatch("{id:guid}/deactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeactivateAsync([FromServices] DeactivateUserUsecase usecase, [FromRoute] Guid id, CancellationToken ct)
    {
        var requesterId = Guid.Parse(User.Identity!.Name!);

        await usecase.ExecuteAsync(id, requesterId, ct);
        return NoContent();
    }

}