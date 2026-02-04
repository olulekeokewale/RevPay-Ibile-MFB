

using Acds.Core.AccessManagement.Authentications;
using Acds.Core.AccessManagement.Data;
using Acds.Core.AccessManagement.Services;
using Acds.Core.AccessManagement.Workflows;
using Acds.Core.Http;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Acds.Core.AccessManagement.Infrastructures
{
	/// <summary>
	/// Encapsulates services provided by Data Access Layer
	/// </summary>
	public static class ServiceCollectionExtensions
	{

		public static IServiceCollection AddSecurityDatabaseContext<T>(this IServiceCollection services, IConfiguration config) where T : DbContext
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



		public static IServiceCollection ConfigureSecurityManagement(this IServiceCollection services, IConfiguration config)
		{
			////add db
			services.AddSecurityDatabaseContext<AccessMgmtDbContext>(config);



			services.AddScoped<IRoleRepository, RoleRepository>();
			services.AddScoped<IUserActivationRepository, UserActivationRepository>();
			services.AddScoped<IUserPasswordChangeRequestRepository, UserPasswordChangeRequestRepository>();
			services.AddScoped<IUserPasswordRepository, UserPasswordRepository>();
			services.AddScoped<IUserProfileRepository, UserProfileRepository>();
			services.AddScoped<IUserRepository, UserRepository>();
			services.AddScoped<IUserRoleRepository, UserRoleRepository>();

			services.AddScoped<IPermissionRepository, PermissionRepository>();
			services.AddScoped<IMenuPermissionRepository, MenuPermissionRepository>();
			services.AddScoped<IPageRepository, PageRepository>();

			services.AddScoped<IUserTokenProvider, UserTokenProvider>();

			//

			services.AddScoped<IRoleService, RoleService>();
			services.AddScoped<IUserActivationService, UserActivationService>();
			services.AddScoped<IUserPasswordsService, UserPasswordsService>();
			services.AddScoped<IUserRoleService, UserRoleService>();
			services.AddScoped<IUserService, UserService>();
			services.AddScoped<IPageService, PageService>();
			services.AddScoped<IPermissionService, PermissionService>();

			services.AddScoped<IUserMgmtFlows, UserMgmtFlows>();

			//set default authentication schemes
			var authenticationBuilder = services.AddAuthentication(opt =>
			{
				opt.DefaultAuthenticateScheme = AcdsAuthenicationDefaults.AuthenticationScheme;
				opt.DefaultChallengeScheme = AcdsAuthenicationDefaults.AuthenticationScheme;
				opt.DefaultScheme = AcdsAuthenicationDefaults.AuthenticationScheme;
				opt.DefaultSignInScheme = AcdsAuthenicationDefaults.ExternalAuthenticationScheme;

			}).AddCookie(AcdsAuthenicationDefaults.AuthenticationScheme, opts =>
			{
				opts.Cookie.Name = $"{AcdsCookieDefaults.Prefix}{AcdsCookieDefaults.AuthenticationCookie}";
				opts.Cookie.HttpOnly = true;
				opts.Cookie.SecurePolicy = CookieSecurePolicy.None;
				opts.LoginPath = AcdsAuthenicationDefaults.LoginPath;
				opts.AccessDeniedPath = AcdsAuthenicationDefaults.AccessDeniedPath; 
                opts.ExpireTimeSpan = TimeSpan.FromMinutes(AcdsAuthenicationDefaults.MaxIdleTime); // Session timeout
                opts.SlidingExpiration = false; // Prevent auto-refreshing of the session
                opts.Events.OnValidatePrincipal = async context =>
                {
                    var expiresUtc = context.Properties?.ExpiresUtc;
                    if (expiresUtc.HasValue && expiresUtc.Value < DateTimeOffset.UtcNow)
                    {
                        context.RejectPrincipal(); // Force logout
                        await context.HttpContext.SignOutAsync(AcdsAuthenicationDefaults.AuthenticationScheme);
                    }
                };
            });

			services.AddAuthorization();
			//.AddCookie(options =>
			// {
			//     options.LoginPath = "/Account/Login";
			//     options.AccessDeniedPath = "/Account/AccessDenied";
			// });
			var _userSetting = new UserSettings();
			config.GetSection("UserSettings").Bind(_userSetting);
			services.Configure<UserSettings>(us => us = _userSetting);
			services.AddSingleton<UserSettings>(_userSetting);

			services.AddScoped<Acds.Core.AccessManagement.Authentications.IAuthenticationService, Acds.Core.AccessManagement.Authentications.AuthenticationService>();


			return services;
		}

	}
}