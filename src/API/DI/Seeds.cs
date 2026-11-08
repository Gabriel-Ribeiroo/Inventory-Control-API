namespace API.DI;

using Core.Usecases.Users.SeedAdmin;

public static class Seeds
{

    public async static Task SeedAdminAsync(this WebApplication api)
    {
        using var scope = api.Services.CreateScope();
        var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var seed = scope.ServiceProvider.GetRequiredService<SeedAdminUsecase>();

        var command = new SeedAdminCommand(
            Email: config["AdminSeed:Email"],
            Password: config["AdminSeed:Password"],
            Name: config["AdminSeed:Name"]
        );

        await seed.ExecuteAsync(command, CancellationToken.None); 
    }

}
