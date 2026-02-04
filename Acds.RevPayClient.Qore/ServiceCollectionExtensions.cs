

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Acds.RevPayClient.Qore
{
	/// <summary>
	/// Encapsulates services provided by Data Access Layer
	/// </summary>
	public static class ServiceCollectionExtensions
	{

		public static IServiceCollection AddQoreInfrastructure(this IServiceCollection services, IConfiguration config)
		{
			//IQoreClient

			var qSettings = new QoreSetting();

			config.GetSection("QoreSettings").Bind(qSettings);
			services.Configure<QoreSetting>(x => x = qSettings);
			services.AddSingleton<QoreSetting>(qSettings);
			services.AddScoped<IQoreClient, QoreClient>();

			return services;
		}

	}
}