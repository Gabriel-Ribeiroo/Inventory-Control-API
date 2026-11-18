namespace API.DI;

using Core.Usecases.Categories.Activate;
using Core.Usecases.Categories.Create;
using Core.Usecases.Categories.Deactivate;
using Core.Usecases.Categories.GetAll;
using Core.Usecases.Categories.GetOne;
using Core.Usecases.Products.Activate;
using Core.Usecases.Products.Create;
using Core.Usecases.Products.Deactivate;
using Core.Usecases.Products.GetAll;
using Core.Usecases.Products.GetAllWithLowStock;
using Core.Usecases.Products.GetOne;
using Core.Usecases.SampleData;
using Core.Usecases.Transactions.Create;
using Core.Usecases.Transactions.GetAll;
using Core.Usecases.Transactions.GetOne;
using Core.Usecases.Users.Activate;
using Core.Usecases.Users.Deactivate;
using Core.Usecases.Users.Login;
using Core.Usecases.Users.Register;
using Core.Usecases.Users.SeedAdmin;

public static class Usecases
{
    public static IServiceCollection AddUsecases(this IServiceCollection services)
    {
        services.AddScoped<CreateCategoryUsecase>();
        services.AddScoped<GetAllCategoriesUsecase>();
        services.AddScoped <GetOneCategoryUsecase>();
        services.AddScoped<ActivateCategoryUsecase>();
        services.AddScoped<DeactivateCategoryUsecase>();

        services.AddScoped<CreateProductUsecase>();
        services.AddScoped<GetAllProductsUsecase>();
        services.AddScoped <GetOneProductUsecase>();
        services.AddScoped<ActivateProductUsecase>();
        services.AddScoped<DeactivateProductUsecase>();
        services.AddScoped<GetAllProductsWithLowStockUsecase>();

        services.AddScoped<CreateTransactionUsecase>();
        services.AddScoped<GetAllTransactionsUsecase>();
        services.AddScoped<GetOneTransactionUsecase>();

        services.AddScoped<SeedSampleDataUsecase>();

        services.AddScoped<SeedAdminUsecase>();
        services.AddScoped<LoginUsecase>();
        services.AddScoped<RegisterUsecase>();
        services.AddScoped<ActivateUserUsecase>();
        services.AddScoped<DeactivateUserUsecase>();

        return services; 
    }

}