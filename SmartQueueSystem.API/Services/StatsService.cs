using Microsoft.EntityFrameworkCore;
using SmartQueue.API.Data;
using SmartQueue.API.Dtos;
using SmartQueue.API.Enums;

namespace SmartQueue.API.Services;

public class StatsService(AppDbContext db, AppTime time)
{
    public async Task<StatsResponse> GetStatsAsync(long organizationId, StatsPeriod period)
    {
        var today = time.Today();
        var from = time.StartOfDayUtc(today.AddDays(-(period.Days() - 1)));
        var to = time.StartOfDayUtc(today.AddDays(1));

        var services = await db.Services.Where(s => s.OrganizationId == organizationId).ToListAsync();
        if (services.Count == 0)
            return new StatsResponse(period, from, to, new StatsResponse.TotalsDto(0, 0, 0, 0, 0, 0),
                null, null, [], [], [], Hours(new()));

        var serviceIds = services.Select(s => s.Id).ToList();
        var q = db.Tickets.Where(t => serviceIds.Contains(t.ServiceId)
                                      && t.CreatedAt >= from && t.CreatedAt < to);

        var status = await q.GroupBy(t => t.Status)
            .Select(g => new { g.Key, Total = g.LongCount() })
            .ToDictionaryAsync(x => x.Key, x => x.Total);
        long S(TicketStatus s) => status.GetValueOrDefault(s, 0L);
        var totals = new StatsResponse.TotalsDto(status.Values.Sum(),
            S(TicketStatus.WAITING), S(TicketStatus.CALLED), S(TicketStatus.IN_PROGRESS),
            S(TicketStatus.COMPLETED), S(TicketStatus.SKIPPED));

        var avgWait = await q.Where(t => t.CalledAt != null)
            .Select(t => (double?)(t.CalledAt!.Value - t.CreatedAt).TotalSeconds).AverageAsync();
        var avgHandling = await q.Where(t => t.StartedAt != null && t.FinishedAt != null)
            .Select(t => (double?)(t.FinishedAt!.Value - t.StartedAt!.Value).TotalSeconds).AverageAsync();

        var perService = await q.GroupBy(t => t.ServiceId)
            .Select(g => new { g.Key, Total = g.LongCount() })
            .ToDictionaryAsync(x => x.Key, x => x.Total);
        var byService = services
            .Select(s => new StatsResponse.ServiceStat(s.Id, s.Name, perService.GetValueOrDefault(s.Id, 0L)))
            .ToList();

        var perCounter = await q.Where(t => t.CounterId != null).GroupBy(t => t.CounterId!.Value)
            .Select(g => new { g.Key, Total = g.LongCount() })
            .ToDictionaryAsync(x => x.Key, x => x.Total);
        var counterNames = await db.Counters.Where(c => perCounter.Keys.Contains(c.Id))
            .ToDictionaryAsync(c => c.Id, c => c.Name);
        var byCounter = perCounter
            .Select(e => new StatsResponse.CounterStat(e.Key, counterNames.GetValueOrDefault(e.Key, ""), e.Value))
            .ToList();

        var perAgent = await q.Where(t => t.AgentId != null).GroupBy(t => t.AgentId!.Value)
            .Select(g => new { g.Key, Total = g.LongCount() })
            .ToDictionaryAsync(x => x.Key, x => x.Total);
        var agentNames = await db.Users.Where(u => perAgent.Keys.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.Name);
        var byAgent = perAgent
            .Select(e => new StatsResponse.AgentStat(e.Key, agentNames.GetValueOrDefault(e.Key, ""), e.Value))
            .ToList();

        var created = await q.Select(t => t.CreatedAt).ToListAsync();
        var perHour = created
            .GroupBy(d => TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(d, DateTimeKind.Utc), time.Zone).Hour)
            .ToDictionary(g => g.Key, g => (long)g.Count());

        return new StatsResponse(period, from, to, totals, avgWait, avgHandling,
            byService, byCounter, byAgent, Hours(perHour));
    }

    private static List<StatsResponse.HourStat> Hours(Dictionary<int, long> perHour)
        => Enumerable.Range(0, 24)
            .Select(h => new StatsResponse.HourStat(h, perHour.GetValueOrDefault(h, 0L))).ToList();
}