using Microsoft.AspNetCore.Mvc;
using SmartQueue.API.Dtos;
using SmartQueue.API.Services;

namespace SmartQueue.API.Controllers;

[ApiController]
[Route("api/public")]
public class PublicController(ServiceService serviceService, TicketService ticketService,
                              DisplayService displayService) : ControllerBase
{
    [HttpGet("organizations/{qrToken}/services")]
    public Task<List<ServiceResponse>> Services(string qrToken)
        => serviceService.FindActiveByQrTokenAsync(qrToken);

    [HttpPost("organizations/{qrToken}/services/{serviceId:long}/tickets")]
    public async Task<ActionResult<TicketResponse>> TakeTicket(string qrToken, long serviceId)
        => StatusCode(201, await ticketService.CreateAsync(qrToken, serviceId));

    [HttpGet("tickets/{id:long}")]
    public Task<TicketResponse> Ticket(long id) => ticketService.GetByIdAsync(id);

    [HttpGet("organizations/{qrToken}/display")]
    public Task<DisplayResponse> Display(string qrToken) => displayService.GetDisplayAsync(qrToken);
}