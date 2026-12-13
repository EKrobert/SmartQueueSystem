using Microsoft.EntityFrameworkCore;
using SmartQueue.API.Data;
using SmartQueue.API.Dtos;
using SmartQueue.API.Enums;
using SmartQueue.API.Events;
using SmartQueue.API.Exceptions;
using SmartQueue.API.Models;

namespace SmartQueue.API.Services;

public class TicketService(AppDbContext db, AppTime time, ITicketEventPublisher events)
{
    private static readonly TicketStatus[] Ongoing = { TicketStatus.CALLED, TicketStatus.IN_PROGRESS };

    public async Task<TicketResponse> CreateAsync(string qrToken, long serviceId)
    {
        await using var tx = await db.Database.BeginTransactionAsync();

        await db.Database.ExecuteSqlAsync(
            $"SELECT 1 FROM services WHERE id = {serviceId} FOR UPDATE");

        var service = await db.Services.Include(s => s.Organization)
                          .FirstOrDefaultAsync(s => s.Id == serviceId && s.Organization.QrToken == qrToken)
                      ?? throw Errors.NotFound("Service introuvable");

        if (!service.Active || !service.Organization.Active)
            throw Errors.BadRequest("Ce service n'accepte pas de nouveaux tickets");

        var today = time.Today();
        var max = await db.Tickets
            .Where(t => t.ServiceId == serviceId && t.TicketDate == today)
            .MaxAsync(t => (int?)t.Number) ?? 0;

        var ticket = new Ticket
        {
            ServiceId = serviceId,
            Service = service,
            TicketDate = today,
            Number = max + 1
        };
        db.Tickets.Add(ticket);
        await db.SaveChangesAsync();
        await tx.CommitAsync();

        await PublishAsync(ticket);
        return TicketResponse.From(ticket);
    }

    public async Task<TicketResponse> GetByIdAsync(long ticketId)
        => TicketResponse.From(await FindAsync(ticketId));

    public async Task<List<TicketResponse>> FindByServiceAsync(long organizationId, long serviceId, TicketStatus? status)
    {
        var ok = await db.Services.AnyAsync(s => s.Id == serviceId && s.OrganizationId == organizationId);
        if (!ok) throw Errors.NotFound("Service introuvable");

        var q = Query().Where(t => t.ServiceId == serviceId);
        if (status is not null) q = q.Where(t => t.Status == status);

        var list = await q.OrderBy(t => t.CreatedAt).ToListAsync();
        return list.Select(TicketResponse.From).ToList();
    }

    public async Task<List<TicketResponse>> QueueAsync(long agentId)
    {
        var assignment = await CurrentAssignmentAsync(agentId, forUpdate: false);
        var serviceId = assignment.Counter.ServiceId;
        var today = time.Today();

        var list = await Query()
            .Where(t => t.ServiceId == serviceId && t.Status == TicketStatus.WAITING && t.TicketDate == today)
            .OrderBy(t => t.CreatedAt)
            .ToListAsync();
        return list.Select(TicketResponse.From).ToList();
    }

    public async Task<TicketResponse> CallNextAsync(long agentId)
    {
        await using var tx = await db.Database.BeginTransactionAsync();

        var assignment = await CurrentAssignmentAsync(agentId, forUpdate: true);

        if (await HasOngoingAsync(agentId))
            throw Errors.Conflict("Terminez ou passez votre ticket en cours avant d'en appeler un autre");

        var counter = assignment.Counter;
        if (!counter.Active) throw Errors.BadRequest("Ce guichet est inactif");

        var serviceId = counter.ServiceId;
        var today = time.Today();

        var ids = await db.Database.SqlQuery<long>($"""
            SELECT id AS "Value" FROM tickets
            WHERE service_id = {serviceId} AND status = 'WAITING' AND ticket_date = {today}
            ORDER BY created_at LIMIT 1 FOR UPDATE
            """).ToListAsync();
        if (ids.Count == 0) throw Errors.NotFound("Aucun ticket en attente");

        var ticket = await FindAsync(ids[0]);
        ticket.Status = TicketStatus.CALLED;
        ticket.CounterId = counter.Id;
        ticket.Counter = counter;
        ticket.AgentId = agentId;
        ticket.CalledAt = DateTime.UtcNow;

        await db.SaveChangesAsync();
        await tx.CommitAsync();

        await PublishAsync(ticket);
        return TicketResponse.From(ticket);
    }

    public async Task<TicketResponse> StartAsync(long agentId, long ticketId)
    {
        var t = await FindOwnedAsync(agentId, ticketId, TicketStatus.CALLED);
        t.Status = TicketStatus.IN_PROGRESS;
        t.StartedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        await PublishAsync(t);
        return TicketResponse.From(t);
    }

    public async Task<TicketResponse> CompleteAsync(long agentId, long ticketId)
    {
        var t = await FindOwnedAsync(agentId, ticketId, TicketStatus.IN_PROGRESS);
        t.Status = TicketStatus.COMPLETED;
        t.FinishedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        await PublishAsync(t);
        return TicketResponse.From(t);
    }

    public async Task<TicketResponse> SkipAsync(long agentId, long ticketId)
    {
        var t = await FindOwnedAsync(agentId, ticketId, TicketStatus.CALLED);
        t.Status = TicketStatus.SKIPPED;
        t.FinishedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        await PublishAsync(t);
        return TicketResponse.From(t);
    }

    public async Task<TicketResponse?> CurrentAsync(long agentId)
    {
        var t = await Query()
            .Where(x => x.AgentId == agentId && Ongoing.Contains(x.Status))
            .OrderByDescending(x => x.CalledAt)
            .FirstOrDefaultAsync();
        return t is null ? null : TicketResponse.From(t);
    }

    public async Task<List<TicketResponse>> HistoryAsync(long agentId)
    {
        var list = await Query()
            .Where(t => t.AgentId == agentId &&
                        (t.Status == TicketStatus.COMPLETED || t.Status == TicketStatus.SKIPPED))
            .OrderByDescending(t => t.FinishedAt)
            .Take(100)
            .ToListAsync();
        return list.Select(TicketResponse.From).ToList();
    }

    private IQueryable<Ticket> Query()
        => db.Tickets.Include(t => t.Service).ThenInclude(s => s.Organization).Include(t => t.Counter);

    private async Task<Ticket> FindAsync(long id)
        => await Query().FirstOrDefaultAsync(t => t.Id == id) ?? throw Errors.NotFound("Ticket introuvable");

    private Task<bool> HasOngoingAsync(long agentId)
        => db.Tickets.AnyAsync(t => t.AgentId == agentId && Ongoing.Contains(t.Status));

    private async Task<CounterAgent> CurrentAssignmentAsync(long agentId, bool forUpdate)
    {
        if (forUpdate)
            await db.Database.ExecuteSqlAsync($"""
                SELECT 1 FROM counter_agents WHERE agent_id = {agentId} AND unassigned_at IS NULL FOR UPDATE
                """);

        return await db.CounterAgents.Include(ca => ca.Counter)
                   .FirstOrDefaultAsync(ca => ca.AgentId == agentId && ca.UnassignedAt == null)
               ?? throw Errors.BadRequest("Vous n'êtes affecté à aucun guichet");
    }

    private async Task<Ticket> FindOwnedAsync(long agentId, long ticketId, TicketStatus expected)
    {
        var t = await FindAsync(ticketId);
        if (t.AgentId != agentId) throw Errors.Forbidden("Ce ticket n'est pas le vôtre");
        if (t.Status != expected)
            throw Errors.Conflict($"Statut attendu : {expected}, statut actuel : {t.Status}");
        return t;
    }

    private Task PublishAsync(Ticket t)
        => events.PublishAsync(new TicketEvent(t.Id, t.ServiceId, t.Service.Organization.QrToken));
}