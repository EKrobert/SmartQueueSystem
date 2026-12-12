using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartQueue.API.Configuration;
using SmartQueue.API.Dtos;
using SmartQueue.API.Services;

namespace SmartQueue.API.Controllers;

[ApiController]
[Authorize(Roles = "ADMIN")]
[Route("api/admin")]
public class AdminController(OrganizationService organizationService, UserService userService,
                             QrCodeService qrCodeService) : ControllerBase
{
    private long OrgId => User.ToAuthUser().OrgId;

    [HttpGet("organization")]
    public Task<OrganizationResponse> Organization() => organizationService.GetByIdAsync(OrgId);

    [HttpGet("organization/qr")]
    public async Task<IActionResult> OrganizationQrCode()
        => File(await qrCodeService.GenerateForOrganizationAsync(OrgId), "image/png");

    [HttpPost("agents")]
    public async Task<ActionResult<UserResponse>> CreateAgent(UserCreateRequest request)
        => StatusCode(201, await userService.CreateAgentAsync(OrgId, request));

    [HttpGet("agents")]
    public Task<List<UserResponse>> FindAgents() => userService.FindAgentsAsync(OrgId);

    [HttpPut("agents/{id:long}")]
    public Task<UserResponse> UpdateAgent(long id, UserUpdateRequest request)
        => userService.UpdateAgentAsync(OrgId, id, request);
}