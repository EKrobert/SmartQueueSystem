using SmartQueue.API.Enums;

namespace SmartQueue.API.Models;

public class User : AuditableEntity
{
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public Role Role { get; set; }
    public bool Active { get; set; } = true;

    public long? OrganizationId { get; set; }
    public Organization? Organization { get; set; }

    public List<CounterAgent> CounterAssignments { get; set; } = new();
    public List<Ticket> Tickets { get; set; } = new();
}