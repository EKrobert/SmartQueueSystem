using Microsoft.AspNetCore.SignalR;
using SmartQueue.API.Hubs;

namespace SmartQueue.API.Events;

public record TicketEvent(long TicketId, long ServiceId, string QrToken);

public interface ITicketEventPublisher
{
    Task PublishAsync(TicketEvent e);
}

// Mêmes canaux que ton TicketEventListener Java
public class SignalRTicketEventPublisher(IHubContext<TicketHub> hub) : ITicketEventPublisher
{
    private const string Signal = "changed";

    public async Task PublishAsync(TicketEvent e)
    {
        await hub.Clients.Group($"tickets/{e.TicketId}").SendAsync(Signal);
        await hub.Clients.Group($"services/{e.ServiceId}/queue").SendAsync(Signal);
        await hub.Clients.Group($"organizations/{e.QrToken}/display").SendAsync(Signal);
    }
}