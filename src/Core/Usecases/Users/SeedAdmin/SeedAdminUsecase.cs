namespace Core.Usecases.Users.SeedAdmin;

using Core.Domain.Exceptions;
using Core.Domain.User;
using Core.Out;
using Core.Out.Repositories;
using Lib.Validators.PasswordValidator;

public sealed class SeedAdminUsecase(IUserRepository repo, IPasswordHasher hasher)
{ 

    public async Task ExecuteAsync(SeedAdminCommand command, CancellationToken ct)
    {

        var isThereAnyAdmin = await repo.AnyWithRoleAsync(UserRole.Admin, ct);
        if (isThereAnyAdmin) return;

        if (string.IsNullOrWhiteSpace(command.Email) || string.IsNullOrWhiteSpace(command.Name) || string.IsNullOrWhiteSpace(command.Password))
            throw new InvalidOperationException("Configure AdminSeed:Name, AdminSeed:Email e AdminSeed:Password.");

        var passwordValidationResult = PasswordValidator.Validate(command.Password);

        if (!passwordValidationResult.IsValid)
            throw new ValidationException(errors: passwordValidationResult.Errors);

        var hashedPassword = hasher.Hash(command.Password);

        var admin = User.Create(
            email: command.Email,
            passwordHash: hashedPassword,
            name: command.Name,
            role: UserRole.Admin
        );

        await repo.CreateAsync(admin, ct); 
    }

}
