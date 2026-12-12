using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartQueue.API.Dtos;
using SmartQueue.API.Services;

namespace SmartQueue.API.Controllers;

[ApiController]
[Authorize(Roles = "SUPER_ADMIN")]
[Route("api/super/organizations")]
public class SuperAdminController(OrganizationService organizationService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<OrganizationResponse>> Create(OrganizationCreateRequest request)
        => StatusCode(201, await organizationService.CreateAsync(request));

    [HttpGet]
    public Task<List<OrganizationResponse>> FindAll() => organizationService.FindAllAsync();

    [HttpGet("{id:long}")]
    public Task<OrganizationResponse> GetById(long id) => organizationService.GetByIdAsync(id);

    [HttpPut("{id:long}")]
    public Task<OrganizationResponse> Update(long id, OrganizationUpdateRequest request)
        => organizationService.UpdateAsync(id, request);
}