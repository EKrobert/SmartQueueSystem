using Microsoft.EntityFrameworkCore;
using SmartQueue.API.Data;
using SmartQueue.API.Dtos;
using SmartQueue.API.Exceptions;
using SmartQueue.API.Models;

namespace SmartQueue.API.Services;

public class ServiceService(AppDbContext db)
{
    public async Task<ServiceResponse> CreateAsync(long organizationId, ServiceRequest r)
    {
        if (await db.Services.AnyAsync(s => s.OrganizationId == organizationId && s.Name == r.Name))
            throw Errors.Conflict("Ce service existe déjà");

        var service = new Models.Service
        {
            Name = r.Name,
            Description = r.Description,
            Active = r.IsActive,
            OrganizationId = organizationId
        };
        db.Services.Add(service);
        await db.SaveChangesAsync();
        return ServiceResponse.From(service);
    }

    public async Task<List<ServiceResponse>> FindByOrganizationAsync(long organizationId)
    {
        var list = await db.Services.Where(s => s.OrganizationId == organizationId).ToListAsync();
        return list.Select(ServiceResponse.From).ToList();
    }

    // Services actifs vus par le client qui a scanné le QR code
    public async Task<List<ServiceResponse>> FindActiveByQrTokenAsync(string qrToken)
    {
        var org = await db.Organizations
                      .FirstOrDefaultAsync(o => o.QrToken == qrToken && o.Active)
                  ?? throw Errors.NotFound("Organisation introuvable");

        var list = await db.Services.Where(s => s.OrganizationId == org.Id && s.Active).ToListAsync();
        return list.Select(ServiceResponse.From).ToList();
    }

    public async Task<ServiceResponse> UpdateAsync(long organizationId, long serviceId, ServiceRequest r)
    {
        var service = await db.Services
                          .FirstOrDefaultAsync(s => s.Id == serviceId && s.OrganizationId == organizationId)
                      ?? throw Errors.NotFound("Service introuvable");

        if (service.Name != r.Name &&
            await db.Services.AnyAsync(s => s.OrganizationId == organizationId && s.Name == r.Name))
            throw Errors.Conflict("Ce service existe déjà");

        service.Name = r.Name;
        service.Description = r.Description;
        if (r.Active is not null) service.Active = r.Active.Value;

        await db.SaveChangesAsync();
        return ServiceResponse.From(service);
    }
}