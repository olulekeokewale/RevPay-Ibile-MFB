using System.Net.NetworkInformation;

namespace Acds.Core.NetworkUtil;

public class ConnectivityChecker : IConnectivityChecker
{
    private readonly ConnectivityOptions _options;

    public ConnectivityChecker(ConnectivityOptions options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }
    public string GetClientIpFromContext(object httpContext)
    {
        // Keep this generic — actual ASP.NET Core project will cast to HttpContext
        return httpContext?.ToString() ?? "Unavailable";
    }
    public async Task<bool> IsInternetAvailableAsync()
    {
        try
        {
            using var httpClient = new HttpClient();
            httpClient.Timeout = TimeSpan.FromSeconds(3);

            using var response = await httpClient.GetAsync(_options.TestUrl);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public SignalResult GetSignalStrength()
    {
        try
        {
            foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (ni.OperationalStatus == OperationalStatus.Up)
                {
                    var stats = ni.GetIPStatistics();
                    long received = stats.BytesReceived;
                    long errors = stats.IncomingPacketsWithErrors;

                    if (received > 0)
                    {
                        double quality = 100.0 * (1.0 - (errors / (double)(received + errors)));
                        int strength = (int)Math.Clamp(quality, 0, 100);

                        return new SignalResult
                        {
                            Strength = strength,
                            Color = MapColor(strength)
                        };
                    }
                }
            }
        }
        catch
        {
            // Some platforms (like WebAssembly) may not support NetworkInterface
        }

        return new SignalResult { Strength = -1, Color = "Gray" };
    }

    public string GetLocalIp()
    {
        try
        {
            string hostName = System.Net.Dns.GetHostName();
            var addresses = System.Net.Dns.GetHostAddresses(hostName);

            foreach (var addr in addresses)
            {
                if (addr.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                {
                    return addr.ToString();
                }
            }
        }
        catch { }

        return "Unavailable";
    }

    private static string MapColor(int strength)
    {
        if (strength < 0) return "Grey";       // Not available
        if (strength >= 80) return "Green";    // Strong
        if (strength < 40) return "Red";       // Weak
        return "Yellow";                       // Medium (40–79)
    }

}
