using Microsoft.EntityFrameworkCore;
using SmartQueue.API.Data;
using SmartQueue.API.Dtos;
using SmartQueue.API.Exceptions;
using SmartQueue.API.Models;

namespace SmartQueue.API.Services;

public class CounterService(AppDbContext db)
{
    public async Task<CounterResponse> CreateAsync(long organizationId, long serviceId, CounterRequest r)
    {
        var serviceExists = await db.Services
            .AnyAsync(s => s.Id == serviceId && s.OrganizationId == organizationId);
        if (!serviceExists) throw Errors.NotFound("Service introuvable");

        if (await db.Counters.AnyAsync(c => c.ServiceId == serviceId && c.Name == r.Name))
            throw Errors.Conflict("Ce guichet existe déjà dans ce service");

        var counter = new Counter { Name = r.Name, ServiceId = serviceId };
        db.Counters.Add(counter);
        await db.SaveChangesAsync();
        return CounterResponse.From(counter);
    }

    public async Task<List<CounterResponse>> FindByServiceAsync(long organizationId, long serviceId)
    {
        var list = await db.Counters
            .Where(c => c.ServiceId == serviceId && c.Service.OrganizationId == organizationId)
            .ToListAsync();
        return list.Select(CounterResponse.From).ToList();
    }

    public async Task<CounterResponse> UpdateAsync(long organizationId, long counterId, CounterRequest r)
    {
        var counter = await db.Counters
                          .FirstOrDefaultAsync(c => c.Id == counterId && c.Service.OrganizationId == organizationId)
                      ?? throw Errors.NotFound("Guichet introuvable");

        if (counter.Name != r.Name &&
            await db.Counters.AnyAsync(c => c.ServiceId == counter.ServiceId && c.Name == r.Name))
            throw Errors.Conflict("Ce guichet existe déjà dans ce service");

        counter.Name = r.Name;
        if (r.Active is not null) counter.Active = r.Active.Value;

        await db.SaveChangesAsync();
        return CounterResponse.From(counter);
    }
}