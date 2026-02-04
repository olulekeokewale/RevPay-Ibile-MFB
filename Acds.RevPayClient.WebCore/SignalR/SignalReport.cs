using Acds.Core.NetworkUtil;

namespace Acds.RevPayClient.WebCore.SignalR; // for SignalResult

public class SignalReport
{
    public string LocalIp { get; set; } = string.Empty;
    public SignalResult Signal { get; set; } = new SignalResult(); // from your library
    public bool InternetAvailable { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}