using Microsoft.AspNetCore.SignalR;

namespace SmartQueue.API.Hubs;

public class TicketHub : Hub
{
    public Task Subscribe(string topic) => Groups.AddToGroupAsync(Context.ConnectionId, topic);
    public Task Unsubscribe(string topic) => Groups.RemoveFromGroupAsync(Context.ConnectionId, topic);
}