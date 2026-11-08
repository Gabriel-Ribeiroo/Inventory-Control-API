namespace API.DI;

using Adapters.Out;
using Core.Out;

public static class Services
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddSingleton<IPasswordHasher, PasswordHasher>();

        return services;
    }

}
