namespace API.DI;

using Adapters.Out.Db;
using Core.Out;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

public static class DatabaseDI
{
	public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
	{
		var connectionString = configuration.GetConnectionString("DefaultConnection")
				?? throw new InvalidOperationException("Connection string 'DefaultConnection' não encontrada.");

		services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));
		services.AddScoped<IUnitOfWork, UnitOfWork>();

		return services;
	}
}
