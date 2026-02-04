using Acds.Core.NetworkUtil;
using Acds.RevPayClient.WebCore.SignalR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace Acds.RevPayClient.WebCore.Controllers;

[ApiController]
[Route("api/network")]
public class NetworkController : ControllerBase
{
    private readonly IHubContext<NetworkHub> _hubContext;
    private readonly IConnectivityChecker _networkService;

    public NetworkController(IConnectivityChecker networkService, IHubContext<NetworkHub> hubContext)
    {
        _networkService = networkService;
        _hubContext = hubContext;
    }

    [HttpGet("signal")]
    public IActionResult GetSignal()
    {
        var signal = _networkService.GetSignalStrength();
        return Ok(signal); // SignalResult could include bars, strength %, etc.
    }

    [HttpGet("internet")]
    public async Task<IActionResult> CheckInternet()
    {
        bool available = await _networkService.IsInternetAvailableAsync();
        return Ok(new { InternetAvailable = available });
    }

    [HttpGet("local-ip")]
    public IActionResult LocalIp()
    {
        return Ok(new { LocalIp = _networkService.GetLocalIp() });
    }

    [HttpGet("client-ip")]
    public IActionResult ClientIp()
    {
        var clientIp = _networkService.GetLocalIp();
        return Ok(new { ClientIp = clientIp });
    }

    [HttpPost("report")]
    public async Task<IActionResult> ReceiveReport([FromBody] SignalReport report)
    {
        // Save to DB if needed

        // Push to all connected SignalR clients
        await _hubContext.Clients.All.SendAsync("ReceiveSignalUpdate", report);

        return Ok(new { Status = "Received" });
    }

   
}

 
 