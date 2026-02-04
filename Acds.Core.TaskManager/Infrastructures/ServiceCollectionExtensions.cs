

using Acds.Core.TaskManager.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Acds.Core.TaskManager.Infrastructures
{
	/// <summary>
	/// Encapsulates services provided by Data Access Layer
	/// </summary>
	public static class ServiceCollectionExtensions
	{

		public static IServiceCollection AddTaskManagerDatabaseContext<T>(this IServiceCollection services, IConfiguration config) where T : DbContext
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



		public static IServiceCollection ConfigureTaskManagement(this IServiceCollection services, IConfiguration config)
		{
			////add db
			services.AddTaskManagerDatabaseContext<ScheduleTaskDbContext>(config);
			//services.AddScoped<IScheduleTaskRepository, ScheduleTaskRepository>();

			//// Register your services with appropriate lifetimes
			services.AddScoped<ITaskFactory, TaskFactory>();
			services.AddScoped<IScheduleTaskRepository, ScheduleTaskRepository>();
			services.AddHostedService<TaskSchedulerService>();

			return services;
		}

	}
}