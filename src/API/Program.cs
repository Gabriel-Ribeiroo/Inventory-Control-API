namespace API; 

using API.DI;
using Adapters.In.Middlewares;

public partial class Program() {

    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddOpenApi();
        builder.Services.AddUsecases();
        builder.Services.AddRepositories();
        builder.Services.AddAdaptersControllers();
        builder.Services.AddDatabase(builder.Configuration);

        var app = builder.Build();

        app.UseErrorHandling();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment()) app.MapOpenApi();

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapControllers();

        app.Run();

    }

}