using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartQueue.API.Configuration;
using SmartQueue.API.Dtos;
using SmartQueue.API.Enums;
using SmartQueue.API.Services;

namespace SmartQueue.API.Controllers;

[ApiController]
[Authorize(Roles = "ADMIN")]
[Route("api/admin")]
public class AdminServiceController(ServiceService serviceService, CounterService counterService,
                                    CounterAgentService counterAgentService,
                                    TicketService ticketService) : ControllerBase
{
    private long OrgId => User.ToAuthUser().OrgId;

    [HttpPost("services")]
    public async Task<ActionResult<ServiceResponse>> CreateService(ServiceRequest request)
        => StatusCode(201, await serviceService.CreateAsync(OrgId, request));

    [HttpGet("services")]
    public Task<List<ServiceResponse>> FindServices() => serviceService.FindByOrganizationAsync(OrgId);

    [HttpPut("services/{id:long}")]
    public Task<ServiceResponse> UpdateService(long id, ServiceRequest request)
        => serviceService.UpdateAsync(OrgId, id, request);

    [HttpPost("services/{serviceId:long}/counters")]
    public async Task<ActionResult<CounterResponse>> CreateCounter(long serviceId, CounterRequest request)
        => StatusCode(201, await counterService.CreateAsync(OrgId, serviceId, request));

    [HttpGet("services/{serviceId:long}/counters")]
    public Task<List<CounterResponse>> FindCounters(long serviceId)
        => counterService.FindByServiceAsync(OrgId, serviceId);

    [HttpPut("counters/{id:long}")]
    public Task<CounterResponse> UpdateCounter(long id, CounterRequest request)
        => counterService.UpdateAsync(OrgId, id, request);

    [HttpPost("counters/{counterId:long}/agents")]
    public async Task<ActionResult<CounterAgentResponse>> AssignAgent(long counterId, CounterAgentRequest request)
        => StatusCode(201, await counterAgentService.AssignAsync(OrgId, counterId, request.AgentId!.Value));

    [HttpGet("counters/{counterId:long}/agents")]
    public Task<List<CounterAgentResponse>> FindCurrentAgents(long counterId)
        => counterAgentService.FindCurrentAsync(OrgId, counterId);

    [HttpDelete("counters/{counterId:long}/agents/{agentId:long}")]
    public async Task<IActionResult> UnassignAgent(long counterId, long agentId)
    {
        await counterAgentService.UnassignAsync(OrgId, counterId, agentId);
        return NoContent();
    }

    [HttpGet("services/{serviceId:long}/tickets")]
    public Task<List<TicketResponse>> FindTickets(long serviceId, [FromQuery] TicketStatus? status)
        => ticketService.FindByServiceAsync(OrgId, serviceId, status);
}