namespace API.DI;

using Core.Usecases.SampleData;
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

    // Depends on the admin created by SeedAdminAsync, so it must run after it
    public async static Task SeedSampleDataAsync(this WebApplication api)
    {
        using var scope = api.Services.CreateScope();
        var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();

        if (!config.GetValue<bool>("SampleData:Enabled")) return;

        var seed = scope.ServiceProvider.GetRequiredService<SeedSampleDataUsecase>();

        await seed.ExecuteAsync(new SeedSampleDataCommand(AdminEmail: config["AdminSeed:Email"]), CancellationToken.None);
    }

}
