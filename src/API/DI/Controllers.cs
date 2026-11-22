namespace API.DI;

using System.Text.Json.Serialization;
using Adapters.In.Controllers.Categories;

public static class Controllers
{
    public static IServiceCollection AddAdaptersControllers(this IServiceCollection services)
    {
        services.AddControllers(options => options.SuppressAsyncSuffixInActionNames = false)
            .AddApplicationPart(typeof(CategoryController).Assembly)
            .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

        return services;
    }

}
