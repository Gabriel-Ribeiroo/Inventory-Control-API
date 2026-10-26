namespace API.DI;

using Core.Usecases.Categories.Create;

public static class Usecases
{
    public static IServiceCollection AddUsecases(this IServiceCollection services)
    {
        services.AddScoped<CreateCategoryUsecase>();
        return services; 
    }

}