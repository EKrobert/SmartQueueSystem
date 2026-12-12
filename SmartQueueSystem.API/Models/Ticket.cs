using SmartQueue.API.Enums;

namespace SmartQueue.API.Models;

public class Ticket : BaseEntity
{
    public int Number { get; set; }
    public TicketStatus Status { get; set; } = TicketStatus.WAITING;

    public DateTime CreatedAt { get; set; }
    public DateTime? CalledAt { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? FinishedAt { get; set; }

    public long ServiceId { get; set; }
    public Service Service { get; set; } = null!;

    public long? CounterId { get; set; }
    public Counter? Counter { get; set; }

    public long? AgentId { get; set; }
    public User? Agent { get; set; }

    public DateOnly TicketDate { get; set; }
}