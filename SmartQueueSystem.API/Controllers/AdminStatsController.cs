using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartQueue.API.Configuration;
using SmartQueue.API.Dtos;
using SmartQueue.API.Enums;
using SmartQueue.API.Services;

namespace SmartQueue.API.Controllers;

[ApiController]
[Authorize(Roles = "ADMIN")]
[Route("api/admin/stats")]
public class AdminStatsController(StatsService statsService) : ControllerBase
{
    [HttpGet]
    public Task<StatsResponse> Stats([FromQuery] StatsPeriod period = StatsPeriod.TODAY)
        => statsService.GetStatsAsync(User.ToAuthUser().OrgId, period);
}