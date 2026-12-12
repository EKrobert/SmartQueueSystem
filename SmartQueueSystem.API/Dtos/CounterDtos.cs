using System.ComponentModel.DataAnnotations;
using SmartQueue.API.Models;

namespace SmartQueue.API.Dtos;

public record CounterRequest(
    [Required] string Name,
    bool? Active);

public record CounterResponse(
    long Id, string Name, bool Active, long ServiceId,
    DateTime CreatedAt, DateTime UpdatedAt)
{
    public static CounterResponse From(Counter c) => new(
        c.Id, c.Name, c.Active, c.ServiceId, c.CreatedAt, c.UpdatedAt);
}

public record CounterAgentRequest(
    [Required] long? AgentId);

public record CounterAgentResponse(
    long Id, long CounterId, long AgentId, DateTime AssignedAt, DateTime? UnassignedAt)
{
    public static CounterAgentResponse From(CounterAgent ca) => new(
        ca.Id, ca.CounterId, ca.AgentId, ca.AssignedAt, ca.UnassignedAt);
}

// Nécessite d'avoir chargé Counter et Counter.Service (Include)
public record AgentAssignmentResponse(
    long CounterId, string CounterName, bool CounterActive,
    long ServiceId, string ServiceName, bool ServiceActive)
{
    public static AgentAssignmentResponse From(CounterAgent ca) => new(
        ca.Counter.Id, ca.Counter.Name, ca.Counter.Active,
        ca.Counter.Service.Id, ca.Counter.Service.Name, ca.Counter.Service.Active);
}