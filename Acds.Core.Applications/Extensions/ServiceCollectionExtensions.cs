

using Acds.Core.Applications.Applications;
using Acds.Core.Applications.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Acds.Core.Applications
{
	/// <summary>
	/// Encapsulates services provided by Data Access Layer
	/// </summary>
	public static class ServiceCollectionExtensions
	{

		public static IServiceCollection AddApplicationDatabaseContext<T>(this IServiceCollection services, IConfiguration config) where T : DbContext
		{
			var connectionString = config.GetConnectionString("Default");
			services.AddMSSQL<T>(connectionString);
			return services;
		}

		private static IServiceCollection AddMSSQL<T>(this IServiceCollection services, string connectionString) where T : DbContext
		{
			services.AddDbContext<T>(m => m.UseSqlServer(connectionString, e => e.MigrationsAssembly(typeof(T).Assembly.FullName)));
			using var scope = services.BuildServiceProvider().CreateScope();
			var dbContext = scope.ServiceProvider.GetRequiredService<T>();
			//  dbContext.Database.Migrate();
			return services;
		}



		public static IServiceCollection ConfigureApplicationManagement(this IServiceCollection services, IConfiguration config)
		{
			////add db
			services.AddApplicationDatabaseContext<ApplicationsDbContext>(config);

			services.AddScoped<IApplicationRepository, ApplicationRepository>();
			services.AddScoped<IMenuRepository, MenuRepository>();
			services.AddScoped<IApplicationServices, ApplicationServices>();
			services.AddScoped<IMenuService, MenuService>();

			services.AddScoped<IAppTokenProvider, AppTokenProvider>();
			services.AddScoped<IMenuService, MenuService>();

			return services;
		}

	}
}