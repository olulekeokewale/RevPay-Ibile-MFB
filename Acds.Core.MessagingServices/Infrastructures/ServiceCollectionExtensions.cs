

using Acds.Core.MessagingServices.Email;
using Acds.Core.MessagingServices.Messages;
using Acds.Core.MessagingServices.Sms;
using Acds.Core.MessagingServices.Tokens;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Acds.Core.MessagingServices.Infrastructures
{
	/// <summary>
	/// Encapsulates services provided by Data Access Layer
	/// </summary>
	public static class ServiceCollectionExtensions
	{

		public static IServiceCollection AddMessagingDatabaseContext<T>(this IServiceCollection services, IConfiguration config) where T : DbContext
		{
			var connectionString = config.GetConnectionString("Default");
			services.AddMSSQL<T>(connectionString);
			return services;
		}

		private static IServiceCollection AddMSSQL<T>(this IServiceCollection services, string connectionString) where T : DbContext
		{
			//services.AddDbContext<T>(m => m.UseSqlServer(connectionString, e => e.MigrationsAssembly(typeof(T).Assembly.FullName)));
            services.AddDbContext<MessagingServiceDbContext>(options =>
										options.UseSqlServer(connectionString)); // Adjust based on your DB provider


            using var scope = services.BuildServiceProvider().CreateScope();
			var dbContext = scope.ServiceProvider.GetRequiredService<T>();
			//  dbContext.Database.Migrate();
			return services;
		}



		public static IServiceCollection ConfigureMessaging(this IServiceCollection services, IConfiguration config)
		{
			////add db
			services.AddMessagingDatabaseContext<MessagingServiceDbContext>(config);



			services.AddScoped<IEmailAccountRepository, EmailAccountRepository>();
			services.AddScoped<IMessageTemplateRepository, MessageTemplateRepository>();
			services.AddScoped<IQueuedEmailRepository, QueuedEmailRepository>();

			services.AddScoped<IQueuedEmailService, QueuedEmailService>();
			services.AddScoped<IEmailAccountService, EmailAccountService>();
			services.AddScoped<IEmailSender, EmailSender>();
			services.AddScoped<IMessageTemplateService, MessageTemplateService>();


			services.AddScoped<ITokenizer, Tokenizer>();

			var _msgTmpSetting = new MessageTemplatesSettings();
			config.GetSection("MessageTemplatesSettings").Bind(_msgTmpSetting);
			services.Configure<MessageTemplatesSettings>(us => us = _msgTmpSetting);
			services.AddSingleton<MessageTemplatesSettings>(_msgTmpSetting);

			//  services.AddTransient<ITask, QueuedMessagesSendTask>();

			return services;
		}

	}
}