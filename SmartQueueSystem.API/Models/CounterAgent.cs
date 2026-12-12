namespace SmartQueue.API.Models;

public class CounterAgent : BaseEntity
{
    public long CounterId { get; set; }
    public Counter Counter { get; set; } = null!;

    public long AgentId { get; set; }
    public User Agent { get; set; } = null!;

    public DateTime AssignedAt { get; set; }
    public DateTime? UnassignedAt { get; set; }
}