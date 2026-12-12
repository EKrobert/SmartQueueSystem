using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartQueue.API.Configuration;
using SmartQueue.API.Dtos;
using SmartQueue.API.Services;

namespace SmartQueue.API.Controllers;

[ApiController]
[Authorize(Roles = "AGENT")]
[Route("api/agent")]
public class AgentController(TicketService ticketService, CounterAgentService counterAgentService)
    : ControllerBase
{
    private long AgentId => User.ToAuthUser().Id;

    [HttpGet("queue")]
    public Task<List<TicketResponse>> Queue() => ticketService.QueueAsync(AgentId);

    [HttpPost("tickets/call-next")]
    public Task<TicketResponse> CallNext() => ticketService.CallNextAsync(AgentId);

    [HttpPost("tickets/{id:long}/start")]
    public Task<TicketResponse> Start(long id) => ticketService.StartAsync(AgentId, id);

    [HttpPost("tickets/{id:long}/complete")]
    public Task<TicketResponse> Complete(long id) => ticketService.CompleteAsync(AgentId, id);

    [HttpPost("tickets/{id:long}/skip")]
    public Task<TicketResponse> Skip(long id) => ticketService.SkipAsync(AgentId, id);

    [HttpGet("assignment")]
    public Task<AgentAssignmentResponse> Assignment() => counterAgentService.GetAssignmentAsync(AgentId);

    [HttpGet("tickets/current")]
    public async Task<ActionResult<TicketResponse>> Current()
    {
        var t = await ticketService.CurrentAsync(AgentId);
        return t is null ? NoContent() : Ok(t);
    }

    [HttpGet("tickets/history")]
    public Task<List<TicketResponse>> History() => ticketService.HistoryAsync(AgentId);
}