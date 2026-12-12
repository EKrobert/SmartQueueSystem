using Microsoft.EntityFrameworkCore;
using SmartQueue.API.Enums;
using SmartQueue.API.Models;
using SmartQueue.API.Services;

namespace SmartQueue.API.Data;

public static class DataSeeder
{
    public static async Task RunAsync(IServiceProvider sp)
    {
        using var scope = sp.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var users = scope.ServiceProvider.GetRequiredService<UserService>();
        var cfg = scope.ServiceProvider.GetRequiredService<IConfiguration>();

        await db.Database.MigrateAsync();

        // Super admin
        var superEmail = cfg["SuperAdmin:Email"]!;
        if (!await db.Users.AnyAsync(u => u.Email == superEmail.Trim().ToLower()))
            await users.CreateAsync(null, "Super Admin", superEmail, cfg["SuperAdmin:Password"]!, Role.SUPER_ADMIN);

        // Organisation démo + son admin
        var adminEmail = cfg["Seed:AdminEmail"]!;
        if (await db.Users.AnyAsync(u => u.Email == adminEmail.Trim().ToLower())) return;

        await using var tx = await db.Database.BeginTransactionAsync();
        var org = new Organization { Name = cfg["Seed:OrganizationName"]!, Address = "Casablanca" };
        db.Organizations.Add(org);
        await db.SaveChangesAsync();
        await users.CreateAsync(org.Id, "Administrateur", adminEmail, cfg["Seed:AdminPassword"]!, Role.ADMIN);
        await tx.CommitAsync();
    }
}