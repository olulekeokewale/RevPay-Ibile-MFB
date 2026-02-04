using Acds.Core.AccessManagement.Authentications;
using Acds.Core.AccessManagement.Infrastructures;
using Acds.Core.Applications;
using Acds.Core.AuditManagement.Infrastructure;
using Acds.Core.CommonHelper;
using Acds.Core.Extensions;
using Acds.Core.Infrastructure;
using Acds.Core.MessagingServices.Infrastructures;
using Acds.Core.NetworkUtil;
using Acds.Core.SettingsManagement.Modules;
using Acds.Core.TaskManager.Infrastructures;
using Acds.RevPayClient.DataAccess.Modules;
using Acds.RevPayClient.Qore;
using Acds.RevPayClient.RevPayApis;
using Acds.RevPayClient.Services;
using Acds.RevPayClient.WebCore.Infrastructures;
using Acds.RevPayClient.WebCore.SignalR;


var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;

// --- Services registration ---
CommonHelper.DefaultFileProvider = new AcdsFileProvider(builder.Environment);

var ebsRcmSettings = new EbsRcmSettings();
configuration.GetSection("EbsRcmSettings").Bind(ebsRcmSettings);
builder.Services.AddSingleton(ebsRcmSettings);

builder.Services.ConfigureCoreSettings(configuration);
builder.Services.ConfigureAuditManagement(configuration);
builder.Services.ConfigureSettingManagement(configuration);
builder.Services.ConfigureSecurityManagement(configuration);
builder.Services.ConfigureApplicationManagement(configuration);
builder.Services.ConfigureMessaging(configuration);
builder.Services.ConfigureTaskManagement(configuration);
builder.Services.AddSignalR();
builder.Services.AddHttpClient();
builder.Services.AddNetworkUtility(configuration);

builder.Services.AddScoped<IEbsRcmService, EbsRcmService>();
builder.Services.AddRevPayClientDataInfrastructure(configuration);
builder.Services.ConfigureRevPayClientServices(configuration);
builder.Services.AddQoreInfrastructure(configuration);

builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<NetworkSignalReporter>();
builder.Services.AddHostedService<SignalReportingService>();
// Logging
builder.Logging.ClearProviders();
builder.Logging.AddLog4Net("log4net.config");

var app = builder.Build();

// --- Middleware ---
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseHttpsRedirection();
    app.UseHsts();
}

app.UseMiddleware<AcdsExceptionHandlerMiddleware>();
app.UseMiddleware<SessionTimeoutMiddleware>();
app.UseMiddleware<OriginalUrlMiddleware>();

app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.UseStatusCodePagesWithReExecute("/notfound");

// --- Top-level route registrations ---
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapAreaControllerRoute(
    name: "Admin",
    areaName: "Admin",
    pattern: "Admin/{controller=Home}/{action=Index}/{id?}");

app.MapAreaControllerRoute(
    name: "Teller",
    areaName: "Teller",
    pattern: "Teller/{controller=Home}/{action=Index}/{id?}");

// Map a route to show all registered endpoints
app.MapGet("/routes", async context =>
{
    var endpointDataSource = context.RequestServices.GetRequiredService<EndpointDataSource>();
    var routes = endpointDataSource.Endpoints
        .OfType<RouteEndpoint>()
        .Select(e => new { e.RoutePattern.RawText, e.DisplayName, e.RoutePattern });
    await context.Response.WriteAsJsonAsync(routes);
});

app.Map("/favicon.ico", appBuilder => { });
app.MapHub<NetworkHub>("/networkHub"); // <-- this defines the route
app.Run();
