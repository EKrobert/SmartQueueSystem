namespace SmartQueue.API.Models;

public class Service : AuditableEntity
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public bool Active { get; set; } = true;

    public long OrganizationId { get; set; }
    public Organization Organization { get; set; } = null!;

    public List<Counter> Counters { get; set; } = new();
    public List<Ticket> Tickets { get; set; } = new();
}