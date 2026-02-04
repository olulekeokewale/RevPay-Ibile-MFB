

using Acds.Core.SettingsManagement.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Acds.Core.SettingsManagement.Modules
{
	/// <summary>
	/// Encapsulates services provided by Data Access Layer
	/// </summary>
	public static class ServiceCollectionExtensions
	{

		public static IServiceCollection AddSettingDatabaseContext<T>(this IServiceCollection services, IConfiguration config) where T : DbContext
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



		public static IServiceCollection ConfigureSettingManagement(this IServiceCollection services, IConfiguration config)
		{
			////add db
			services.AddSettingDatabaseContext<SettingsDbContext>(config);

			services.AddScoped<ISettingRepository, SettingRepository>();
			services.AddScoped<ISettingService, SettingService>();

			return services;
		}

	}
}