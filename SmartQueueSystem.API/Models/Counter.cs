namespace SmartQueue.API.Models;

public class Counter : AuditableEntity
{
    public string Name { get; set; } = null!;
    public bool Active { get; set; } = true;

    public long ServiceId { get; set; }
    public Service Service { get; set; } = null!;

    public List<CounterAgent> CounterAgents { get; set; } = new();
    public List<Ticket> Tickets { get; set; } = new();
}