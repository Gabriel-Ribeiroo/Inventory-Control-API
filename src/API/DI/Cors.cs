namespace API.DI;

public static class Cors
{
    public const string PolicyName = "Frontend";

    public static IServiceCollection AddFrontendCors(this IServiceCollection services, IConfiguration config)
    {
        var origins = config.GetSection("Cors:AllowedOrigins").Get<string[]>();

        if (origins is null || origins.Length == 0)
            throw new InvalidOperationException("Configure Cors:AllowedOrigins com pelo menos uma origem.");

        services.AddCors(options =>
            options.AddPolicy(PolicyName, policy => policy
                .WithOrigins(origins)
                .AllowAnyHeader()
                .AllowAnyMethod()
                .WithExposedHeaders("Location")));

        return services;
    }

    public static IApplicationBuilder UseFrontendCors(this IApplicationBuilder app) =>
        app.UseCors(PolicyName);
}
