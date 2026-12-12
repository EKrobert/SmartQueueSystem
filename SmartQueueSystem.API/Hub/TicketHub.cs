using Microsoft.AspNetCore.SignalR;

namespace SmartQueue.API.Hubs;

// Remplace STOMP : le client s'abonne à un "topic" (groupe), le serveur envoie "changed"
public class TicketHub : Hub
{
    public Task Subscribe(string topic) => Groups.AddToGroupAsync(Context.ConnectionId, topic);
    public Task Unsubscribe(string topic) => Groups.RemoveFromGroupAsync(Context.ConnectionId, topic);
}