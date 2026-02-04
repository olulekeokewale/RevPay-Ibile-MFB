 
using System.Net; 
namespace Acds.Core.NetworkUtil;

public class ClientInfo
{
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

    // For web apps, let the caller pass HttpContext
    public string GetClientIpFromContext(object httpContext)
    {
        // Keep this generic — actual ASP.NET Core project will cast to HttpContext
        return httpContext?.ToString() ?? "Unavailable";
    }
}