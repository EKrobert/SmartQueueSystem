using SmartQueue.API.Enums;
using SmartQueue.API.Models;

namespace SmartQueue.API.Dtos;

// Nécessite d'avoir chargé Service (et Counter si présent)
public record TicketResponse(
    long Id, int Number, TicketStatus Status,
    long ServiceId, string ServiceName,
    long? CounterId, string? CounterName, long? AgentId,
    DateTime CreatedAt, DateTime? CalledAt, DateTime? StartedAt, DateTime? FinishedAt)
{
    public static TicketResponse From(Ticket t) => new(
        t.Id, t.Number, t.Status,
        t.Service.Id, t.Service.Name,
        t.Counter?.Id, t.Counter?.Name, t.Agent?.Id,
        t.CreatedAt, t.CalledAt, t.StartedAt, t.FinishedAt);
}

public record DisplayResponse(string OrganizationName, List<DisplayResponse.ServiceBlock> Services)
{
    public record ServiceBlock(long ServiceId, string Name, long Waiting, List<CounterCard> Counters);

    // TicketNumber, Status et CalledAt sont null quand le guichet est disponible
    public record CounterCard(long CounterId, string Name, int? TicketNumber,
                              TicketStatus? Status, DateTime? CalledAt);
}

public record StatsResponse(
    StatsPeriod Period,
    DateTime From,
    DateTime To,
    StatsResponse.TotalsDto Totals,
    double? AvgWaitSeconds,
    double? AvgHandlingSeconds,
    List<StatsResponse.ServiceStat> ByService,
    List<StatsResponse.CounterStat> ByCounter,
    List<StatsResponse.AgentStat> ByAgent,
    List<StatsResponse.HourStat> ByHour)
{
    public record TotalsDto(long Created, long Waiting, long Called, long InProgress, long Completed, long Skipped);
    public record ServiceStat(long ServiceId, string Name, long Tickets);
    public record CounterStat(long CounterId, string Name, long Tickets);
    public record AgentStat(long AgentId, string Name, long Tickets);
    public record HourStat(int Hour, long Tickets);
}