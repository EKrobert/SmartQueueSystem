using Microsoft.EntityFrameworkCore;
using SmartQueue.API.Data;
using SmartQueue.API.Dtos;
using SmartQueue.API.Enums;
using SmartQueue.API.Exceptions;
using SmartQueue.API.Models;

namespace SmartQueue.API.Services;

public class DisplayService(AppDbContext db, AppTime time)
{
    public async Task<DisplayResponse> GetDisplayAsync(string qrToken)
    {
        var org = await db.Organizations.FirstOrDefaultAsync(o => o.QrToken == qrToken && o.Active)
                  ?? throw Errors.NotFound("Organisation introuvable");

        var today = time.Today();

        var called = await db.Tickets
            .Where(t => t.Service.Organization.QrToken == qrToken && t.CounterId != null
                        && t.TicketDate == today
                        && (t.Status == TicketStatus.CALLED || t.Status == TicketStatus.IN_PROGRESS))
            .OrderByDescending(t => t.CalledAt)
            .ToListAsync();
        var currentByCounter = called.GroupBy(t => t.CounterId!.Value)
            .ToDictionary(g => g.Key, g => g.First());

        var waiting = await db.Tickets
            .Where(t => t.Service.Organization.QrToken == qrToken
                        && t.Status == TicketStatus.WAITING && t.TicketDate == today)
            .GroupBy(t => t.ServiceId)
            .Select(g => new { Id = g.Key, Total = g.LongCount() })
            .ToDictionaryAsync(x => x.Id, x => x.Total);

        var assignments = await db.CounterAgents
            .Include(ca => ca.Counter).ThenInclude(c => c.Service)
            .Where(ca => ca.UnassignedAt == null && ca.Counter.Service.Organization.QrToken == qrToken)
            .ToListAsync();

        var counters = assignments.Select(ca => ca.Counter)
            .Where(c => c.Active && c.Service.Active)
            .DistinctBy(c => c.Id)
            .ToList();

        var blocks = counters.GroupBy(c => c.Service)
            .OrderBy(g => g.Key.Name.ToLowerInvariant())
            .Select(g => new DisplayResponse.ServiceBlock(
                g.Key.Id, g.Key.Name, waiting.GetValueOrDefault(g.Key.Id, 0L),
                g.OrderBy(c => c.Name.ToLowerInvariant())
                 .Select(c => ToCard(c, currentByCounter.GetValueOrDefault(c.Id)))
                 .ToList()))
            .ToList();

        return new DisplayResponse(org.Name, blocks);
    }

    private static DisplayResponse.CounterCard ToCard(Counter c, Ticket? t)
        => t is null
            ? new(c.Id, c.Name, null, null, null)
            : new(c.Id, c.Name, t.Number, t.Status, t.CalledAt);
}