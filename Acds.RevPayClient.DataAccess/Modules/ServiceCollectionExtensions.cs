

using Acds.Core.Persistence;
using Acds.RevPayClient.DataAccess.Repositories;
using Acds.RevPayClient.Domain.BusinessObjects.Collections;
using Acds.RevPayClient.Domain.Repositories.Bills;
using Acds.RevPayClient.Domain.Repositories.Branches;
using Acds.RevPayClient.Domain.Repositories.EbsRcm;
using Acds.RevPayClient.Domain.Repositories.Sweeps;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Acds.RevPayClient.DataAccess.Modules
{
	/// <summary>
	/// Encapsulates services provided by Data Access Layer
	/// </summary>
	public static class ServiceCollectionExtensions
	{

		public static IServiceCollection AddDatabaseContext<T> ( this IServiceCollection services, IConfiguration config ) where T : DbContext
		{
			var connectionString = config.GetConnectionString("Default");
			services.AddMSSQL<T>(connectionString);
			return services;
		}

		private static IServiceCollection AddMSSQL<T> ( this IServiceCollection services, string connectionString ) where T : DbContext
		{
			services.AddDbContext<T>(m => m.UseSqlServer(connectionString, e => e.MigrationsAssembly(typeof(T).Assembly.FullName)));
			using var scope = services.BuildServiceProvider().CreateScope();
			var dbContext = scope.ServiceProvider.GetRequiredService<T>();
			//  dbContext.Database.Migrate();
			return services;
		}



		public static IServiceCollection AddRevPayClientDataInfrastructure ( this IServiceCollection services, IConfiguration config )
		{
			////add db
			services.AddDatabaseContext<RevPayClientDbContext>(config);
			services.AddScoped<IUnitOfWork, RevPayClientDbContext>();
			services.AddScoped<IBillRepository, BillRepository>();
			services.AddScoped<IBranchRepository, BranchRepository>();
			services.AddScoped<IBranchUserRepository, BranchUserRepository>();
			services.AddScoped<ITransactionRepository, TransactionRepository>();
			services.AddScoped<IDailyTransactionRepository, DailyTransactionRepository>();
			services.AddScoped<IReceiptRepository, ReceiptRepository>();
			services.AddScoped<ISweepRepository, SweepRepository>();
			services.AddScoped<IAccountRepository, AccountRepository>();

			services.AddScoped<IAgencyRepository, AgencyRepository>();
			services.AddScoped<IRevenueRepository, RevenueRepository>();
			services.AddScoped<IBillTypeRepository, BillTypeRepository>();

			return services;
		}

	}
}