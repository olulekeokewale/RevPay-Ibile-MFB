

using Acds.Core.Cryptography;
using Acds.Core.Cryptography.Acds.Core.Cryptography;
using Acds.Core.DependencyInjection;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Acds.Core.Infrastructure
{
	/// <summary>
	/// Encapsulates services provided by Data Access Layer
	/// </summary>
	public static class ServiceCollectionExtensions
	{



		public static IServiceCollection ConfigureCoreSettings(this IServiceCollection services, IConfiguration config)
		{
			////add db

			services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();
			services.AddSingleton<IDependencyManager, DependencyManager>();

			services.AddScoped<IEncryptionService, EncryptionService>(); //EncryptionService
			services.AddScoped<IEnhancedEncryptionService, EnhancedEncryptionService>(); //EncryptionService

			services.AddScoped<IWebHelper, WebHelper>();
			// services.AddScoped<IAcdsFileProvider , AcdsFileProvider>();

			var _securitySettings = new SecuritySettings();
			config.GetSection("SecuritySettings").Bind(_securitySettings);
			services.Configure<SecuritySettings>(us => us = _securitySettings);
			services.AddSingleton<SecuritySettings>(_securitySettings);



			return services;
		}

	}
}