

using Acds.Core.AuditManagement.Audit;
using Acds.Core.AuditManagement.Filters;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Acds.Core.AuditManagement.Infrastructure
{
	/// <summary>
	/// Encapsulates services provided by Data Access Layer
	/// </summary>
	public static class ServiceCollectionExtensions
	{

		public static IServiceCollection AddAuditDatabaseContext<T>(this IServiceCollection services, IConfiguration config) where T : DbContext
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



		public static IServiceCollection ConfigureAuditManagement(this IServiceCollection services, IConfiguration config)
		{
			////add db
			services.AddAuditDatabaseContext<AuditDbContext>(config);

			services.AddScoped<IAuditLogRepository, AuditLogRepository>();
			services.AddScoped<IAuditLogService, AuditLogService>();
			services.AddControllersWithViews(options =>
			{
				options.Filters.Add<AuditLogActionAttribute>();
			});
			return services;
		}

	}
}