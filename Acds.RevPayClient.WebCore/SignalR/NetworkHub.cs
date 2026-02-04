namespace Acds.RevPayClient.WebCore.SignalR;

using Microsoft.AspNetCore.SignalR;

public class NetworkHub : Hub
{
    // Optional: methods the client can call
    public async Task SendMessage(string message)
    {
        await Clients.All.SendAsync("ReceiveMessage", message);
    }
}