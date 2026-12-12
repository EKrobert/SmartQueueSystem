using Microsoft.EntityFrameworkCore;
using SmartQueue.API.Data;
using SmartQueue.API.Dtos;
using SmartQueue.API.Enums;
using SmartQueue.API.Exceptions;
using SmartQueue.API.Models;

namespace SmartQueue.API.Services;

public class OrganizationService(AppDbContext db, UserService userService)
{
    public async Task<OrganizationResponse> CreateAsync(OrganizationCreateRequest r)
    {
        // Si l'email est déjà pris, tout est annulé (même transaction)
        await using var tx = await db.Database.BeginTransactionAsync();

        var org = new Organization { Name = r.Name, Address = r.Address };
        db.Organizations.Add(org);
        await db.SaveChangesAsync();

        await userService.CreateAsync(org.Id, r.AdminName, r.AdminEmail, r.AdminPassword, Role.ADMIN);

        await tx.CommitAsync();
        return OrganizationResponse.From(org);
    }

    public async Task<List<OrganizationResponse>> FindAllAsync()
    {
        var list = await db.Organizations.ToListAsync();
        return list.Select(OrganizationResponse.From).ToList();
    }

    public async Task<OrganizationResponse> GetByIdAsync(long id)
        => OrganizationResponse.From(await FindAsync(id));

    public async Task<OrganizationResponse> UpdateAsync(long id, OrganizationUpdateRequest r)
    {
        var org = await FindAsync(id);
        org.Name = r.Name;
        org.Address = r.Address;
        if (r.Active is not null) org.Active = r.Active.Value;
        await db.SaveChangesAsync();
        return OrganizationResponse.From(org);
    }

    private async Task<Organization> FindAsync(long id)
        => await db.Organizations.FindAsync(id) ?? throw Errors.NotFound("Organisation introuvable");
}