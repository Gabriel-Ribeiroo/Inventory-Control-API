namespace API.DI;

using Adapters.In.Controllers.Categories;

public static class Controllers
{
    public static IServiceCollection AddAdaptersControllers(this IServiceCollection services)
    {
        services.AddControllers(options => options.SuppressAsyncSuffixInActionNames = false)
            .AddApplicationPart(typeof(CategoryController).Assembly);

        return services;
    }

}
