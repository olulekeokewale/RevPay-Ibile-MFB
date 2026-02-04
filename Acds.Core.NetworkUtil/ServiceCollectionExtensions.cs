using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
//using Microsoft.Extensions.Options;
//using Microsoft.Extensions.Configuration.Binder; // Add this using directive for Bind extension method

namespace Acds.Core.NetworkUtil;

/// <summary>
/// Encapsulates services provided by Data Access Layer
/// </summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddNetworkUtility(this IServiceCollection services, IConfiguration config)
    {
        var _option = new ConnectivityOptions();
        // config.GetSection("ConnectivityOptions").Bind(_option);
        services.Configure<ConnectivityOptions>(options => config.GetSection("ConnectivityOptions").Bind(options));
        services.AddSingleton<ConnectivityOptions>(_option);

        services.AddSingleton<IConnectivityChecker, ConnectivityChecker>();

        return services;
    }
}