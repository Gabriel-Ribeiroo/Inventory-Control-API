namespace API; 

using Adapters.In.Middlewares;
using API.DI;
using Core.Usecases.Users.SeedAdmin;

public partial class Program {

    public async static Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddOpenApi();
        builder.Services.AddUsecases();
        builder.Services.AddRepositories();
        builder.Services.AddServices();
        builder.Services.AddAdaptersControllers();
        builder.Services.AddDatabase(builder.Configuration);

        var app = builder.Build();
       
        await app.SeedAdminAsync(); 
        app.UseErrorHandling();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment()) app.MapOpenApi();

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapControllers();

        await app.RunAsync();

    }

}