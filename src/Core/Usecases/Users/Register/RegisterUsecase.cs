namespace Core.Usecases.Users.Register;

using Core.Domain.Exceptions;
using Core.Domain.User;
using Core.Out;
using Core.Out.Repositories;
using Lib.Validators.PasswordValidator;

public sealed class RegisterUsecase(IUserRepository repo, IPasswordHasher hasher)
{

    public async Task<RegisterResponse> ExecuteAsync(RegisterCommand command, CancellationToken ct)
    {
       var isEmailAlreadyInUse = await repo.GetByEmailAsync(command.Email, ct);

        if (isEmailAlreadyInUse is not null)
            throw new ConflictException("Este e-mail já está em uso.");

        var passwordValidationResult = PasswordValidator.Validate(command.Password);

        if (!passwordValidationResult.IsValid)
            throw new ValidationException(errors: passwordValidationResult.Errors);

        var user = User.Create(command.Email, command.Name, hasher.Hash(command.Password), UserRole.Operator);
        await repo.CreateAsync(user, ct); 

        return new RegisterResponse(UserResponse.FromUser(user)); 
    }

}
