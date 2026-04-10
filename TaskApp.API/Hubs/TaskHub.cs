using Microsoft.AspNetCore.SignalR;

namespace TaskApp.API.Hubs;

/// <summary>
/// SignalR hub for real-time task updates via WebSockets
/// </summary>
public class TaskHub : Hub
{
    /// <summary>Sends updated stats to all connected clients</summary>
    public async Task SendStatsUpdate(int completed, int pending, int deleted)
    {
        await Clients.All.SendAsync("ReceiveStatsUpdate", completed, pending, deleted);
    }
}