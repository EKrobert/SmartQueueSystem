using Microsoft.EntityFrameworkCore;
using SmartQueue.API.Data;
using SmartQueue.API.Dtos;
using SmartQueue.API.Enums;
using SmartQueue.API.Exceptions;
using SmartQueue.API.Models;

namespace SmartQueue.API.Services;

public class UserService(AppDbContext db)
{
    // organizationId nul pour un super admin
    public async Task<UserResponse> CreateAsync(long? organizationId, string name, string email,
                                                string password, Role role)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        if (await db.Users.AnyAsync(u => u.Email == normalizedEmail))
            throw Errors.Conflict("Cet email est déjà utilisé");

        var user = new User
        {
            Name = name,
            Email = normalizedEmail,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            Role = role,
            OrganizationId = organizationId
        };
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return UserResponse.From(user);
    }

    public Task<UserResponse> CreateAgentAsync(long organizationId, UserCreateRequest r)
        => CreateAsync(organizationId, r.Name, r.Email, r.Password, Role.AGENT);

    public async Task<List<UserResponse>> FindAgentsAsync(long organizationId)
    {
        var agents = await db.Users
            .Where(u => u.OrganizationId == organizationId && u.Role == Role.AGENT)
            .ToListAsync();
        return agents.Select(UserResponse.From).ToList();
    }

    public async Task<UserResponse> UpdateAgentAsync(long organizationId, long agentId, UserUpdateRequest r)
    {
        var agent = await db.Users.FirstOrDefaultAsync(u =>
                        u.Id == agentId && u.OrganizationId == organizationId && u.Role == Role.AGENT)
                    ?? throw Errors.NotFound("Agent introuvable");

        if (r.Active == false && agent.Active)
        {
            var hasOngoing = await db.Tickets.AnyAsync(t => t.AgentId == agentId &&
                (t.Status == TicketStatus.CALLED || t.Status == TicketStatus.IN_PROGRESS));
            if (hasOngoing)
                throw Errors.Conflict("Cet agent a un ticket en cours : terminez-le ou passez-le d'abord");

            // Un agent désactivé quitte son guichet
            var assignment = await db.CounterAgents
                .FirstOrDefaultAsync(ca => ca.AgentId == agentId && ca.UnassignedAt == null);
            if (assignment is not null) assignment.UnassignedAt = DateTime.UtcNow;
        }

        agent.Name = r.Name;
        if (r.Active is not null) agent.Active = r.Active.Value;

        await db.SaveChangesAsync();
        return UserResponse.From(agent);
    }
}