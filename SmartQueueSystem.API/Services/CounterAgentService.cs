using Microsoft.EntityFrameworkCore;
using SmartQueue.API.Data;
using SmartQueue.API.Dtos;
using SmartQueue.API.Enums;
using SmartQueue.API.Exceptions;
using SmartQueue.API.Models;

namespace SmartQueue.API.Services;

public class CounterAgentService(AppDbContext db)
{
    public async Task<CounterAgentResponse> AssignAsync(long organizationId, long counterId, long agentId)
    {
        var counter = await FindCounterAsync(organizationId, counterId);
        if (!counter.Active) throw Errors.BadRequest("Ce guichet est inactif");

        var agent = await db.Users.FirstOrDefaultAsync(u =>
                        u.Id == agentId && u.OrganizationId == organizationId && u.Role == Role.AGENT)
                    ?? throw Errors.NotFound("Agent introuvable");
        if (!agent.Active) throw Errors.BadRequest("Cet agent est désactivé");

        if (await db.CounterAgents.AnyAsync(ca => ca.AgentId == agentId && ca.UnassignedAt == null))
            throw Errors.Conflict("Cet agent est déjà affecté à un guichet");

        var assignment = new CounterAgent { CounterId = counter.Id, AgentId = agent.Id };
        db.CounterAgents.Add(assignment);
        await db.SaveChangesAsync();
        return CounterAgentResponse.From(assignment);
    }

    // Retire l'agent du guichet ; refusé s'il a un ticket en cours
    public async Task UnassignAsync(long organizationId, long counterId, long agentId)
    {
        await FindCounterAsync(organizationId, counterId);

        var assignment = await db.CounterAgents.FirstOrDefaultAsync(ca =>
                             ca.CounterId == counterId && ca.AgentId == agentId && ca.UnassignedAt == null)
                         ?? throw Errors.NotFound("Aucune affectation en cours");

        var hasOngoing = await db.Tickets.AnyAsync(t => t.AgentId == agentId &&
            (t.Status == TicketStatus.CALLED || t.Status == TicketStatus.IN_PROGRESS));
        if (hasOngoing)
            throw Errors.Conflict("Cet agent a un ticket en cours : il doit d'abord le terminer ou le passer");

        assignment.UnassignedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
    }

    public async Task<List<CounterAgentResponse>> FindCurrentAsync(long organizationId, long counterId)
    {
        await FindCounterAsync(organizationId, counterId);
        var list = await db.CounterAgents
            .Where(ca => ca.CounterId == counterId && ca.UnassignedAt == null)
            .ToListAsync();
        return list.Select(CounterAgentResponse.From).ToList();
    }

    // Ancien AgentAssignmentService.getAssignment
    public async Task<AgentAssignmentResponse> GetAssignmentAsync(long agentId)
    {
        var ca = await db.CounterAgents
                     .Include(x => x.Counter).ThenInclude(c => c.Service)
                     .Where(x => x.AgentId == agentId && x.UnassignedAt == null)
                     .OrderByDescending(x => x.AssignedAt)
                     .FirstOrDefaultAsync()
                 ?? throw Errors.BadRequest("Vous n'êtes affecté à aucun guichet");
        return AgentAssignmentResponse.From(ca);
    }

    private async Task<Counter> FindCounterAsync(long organizationId, long counterId)
        => await db.Counters.FirstOrDefaultAsync(c =>
               c.Id == counterId && c.Service.OrganizationId == organizationId)
           ?? throw Errors.NotFound("Guichet introuvable");
}