namespace Core.Usecases.Users.Login;

using Core.Domain.Exceptions;
using Core.Out;
using Core.Out.Auth;
using Core.Out.Repositories;

public sealed class LoginUsecase(IUserRepository repo, IPasswordHasher hasher, ITokenGenerator tokenGenerator)
{

    public async Task<LoginResponse> ExecuteAsync(LoginCommand command, CancellationToken ct)
    {
        var user = await repo.GetByEmailAsync(command.Email, ct);

        if (user is null || !user.IsActive || !hasher.Verify(user.PasswordHash, command.Password))
            throw new UnauthorizedException("E-mail ou senha inválidos.");

        var token = tokenGenerator.Generate(user);

        return new LoginResponse(token.Token, token.ExpiresAt); 
    }

}