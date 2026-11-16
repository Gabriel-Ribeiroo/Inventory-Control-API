namespace API; 

using Adapters.In.Middlewares;
using API.DI;

public partial class Program {

    public async static Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddOpenApi();
        builder.Services.AddUsecases();
        builder.Services.AddRepositories();
        builder.Services.AddServices();
        builder.Services.AddAdaptersControllers();
        builder.Services.AddAuth(builder.Configuration); 
        builder.Services.AddDatabase(builder.Configuration);
        builder.Services.AddFrontendCors(builder.Configuration);

        var app = builder.Build();
       
        await app.SeedAdminAsync();
        await app.SeedSampleDataAsync();
        app.UseErrorHandling();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment()) app.MapOpenApi();

        // Before HttpsRedirection and Authentication so preflight (OPTIONS) is answered without redirect or 401
        app.UseFrontendCors();

        app.UseHttpsRedirection();

        // Must come before UseAuthorization 
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        await app.RunAsync();

    }

}