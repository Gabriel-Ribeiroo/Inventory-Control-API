namespace Adapters.In.Controllers.Users;

using Adapters.In.Controllers.Users.Dtos;
using Core.Usecases.Users.Login;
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

}