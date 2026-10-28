namespace API.DI;

using Core.Usecases.Categories.Create;
using Core.Usecases.Products.Create;
using Core.Usecases.Products.GetAll;
using Core.Usecases.Products.GetOne;

public static class Usecases
{
    public static IServiceCollection AddUsecases(this IServiceCollection services)
    {
        services.AddScoped<CreateCategoryUsecase>();

        services.AddScoped<CreateProductUsecase>();
        services.AddScoped<GetAllProductsUsecase>();
        services.AddScoped <GetOneProductUsecase>(); 

        return services; 
    }

}