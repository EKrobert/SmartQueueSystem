namespace SmartQueue.API.Models;

public class Organization : AuditableEntity
{
    public string Name { get; set; } = null!;
    public string? Address { get; set; }
    public bool Active { get; set; } = true;
    public string QrToken { get; set; } = Guid.NewGuid().ToString();

    public List<User> Users { get; set; } = new();
    public List<Service> Services { get; set; } = new();
}