
using Acds.Core.AccessManagement.Infrastructures;
using Acds.Core.Applications;
using Acds.Core.AuditManagement.Infrastructure;
//using System.Web.Mvc;
using Acds.Core.CommonHelper;
using Acds.Core.Extensions;
using Acds.Core.Infrastructure;
using Acds.Core.MessagingServices.Infrastructures;
using Acds.Core.SettingsManagement.Modules;
using Acds.RevPayClient.DataAccess.Modules;
using Acds.RevPayClient.Qore;
using Acds.RevPayClient.RevPayApis;
using Acds.RevPayClient.Services;
using System.Web.Mvc;





var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;
CommonHelper.DefaultFileProvider = new AcdsFileProvider(builder.Environment);
var ebsRcmSettings = new EbsRcmSettings();
builder.Services.ConfigureCoreSettings(configuration);
configuration.GetSection("EbsRcmSettings").Bind(ebsRcmSettings);
builder.Services.Configure<EbsRcmSettings>(x => x = ebsRcmSettings);

builder.Services.ConfigureAuditManagement(configuration);
builder.Services.ConfigureSettingManagement(configuration);
builder.Services.ConfigureSecurityManagement(configuration);
builder.Services.ConfigureApplicationManagement(configuration);

builder.Services.ConfigureMessaging(configuration);
//
builder.Services.AddSingleton<EbsRcmSettings>(ebsRcmSettings);
builder.Services.AddScoped<IEbsRcmService, EbsRcmService>();



builder.Services.AddRevPayClientDataInfrastructure(configuration);
builder.Services.ConfigureRevPayClientServices(configuration);

builder.Services.AddQoreInfrastructure(configuration);

// Add services to the container.
//builder.Services.AddControllersWithViews();
//.AddRazorOptions(options =>
//{
//	// Clear default locations.
//	options.ViewLocationFormats.Clear();

//	//// Add custom locations.
//	options.ViewLocationFormats.Add("/Views/{1}/{0}.cshtml");
//	//options.ViewLocationFormats.Add("/CustomViews/Shared/{0}.cshtml");
//	//options.ViewLocationFormats.Add("/OtherViews/{1}/{0}.cshtml");
//	//options.ViewLocationFormats.Add("/OtherViews/Shared/{0}.cshtml");
//});
// Configure log4net
builder.Logging.ClearProviders();
builder.Logging.AddLog4Net("log4net.config");

builder.Services.AddMvc();
//builder.Services.AddRazorPages();


// Register IHttpContextAccessor
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.UseDeveloperExceptionPage();
}
else
{
	app.UseHttpsRedirection();
	app.UseHsts();
}
app.UseMiddleware<OriginalUrlMiddleware>();
// Add custom exception handling middleware
app.UseMiddleware<AcdsExceptionHandlerMiddleware>();
//app.UseMiddleware<EfCoreErrorHandlingMiddleware>();
// Handle 404 errors
app.Use(async (context, next) =>
{
	await next();
	if (context.Response.StatusCode == 404)
	{
		context.Request.Path = "/Home/NotFound";
		await next();
	}
});

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Index}/{id?}");

app.UseEndpoints(endpoints =>
{
	endpoints.MapControllerRoute(
	  name: "areas",
	  pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
	);
});

app.UseEndpoints(endpoints =>
{
	endpoints.MapControllerRoute(
		   name: "Default",
		   pattern: "{controller}/{action}/{id}",
		   defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
	   );

	endpoints.MapAreaControllerRoute(
						name: "Teller",
						areaName: "Teller",
						pattern: "Teller/{controller=Home}/{action=Index}");


	endpoints.MapAreaControllerRoute(
			"Supervisor",
			"Supervisor",
			pattern: "Supervisor/{controller=Home}/{action=Index}"
		);
	//endpoints.MapControllerRoute(
	//	name: "default",
	//	pattern: "{controller=Home}/{action=Index}");
	//endpoints.MapRazorPages();
});
app.Run();
