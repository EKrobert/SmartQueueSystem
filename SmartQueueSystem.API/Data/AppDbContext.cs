using Microsoft.EntityFrameworkCore;
using SmartQueue.API.Models;

namespace SmartQueue.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Organization> Organizations => Set<Organization>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<Counter> Counters => Set<Counter>();
    public DbSet<CounterAgent> CounterAgents => Set<CounterAgent>();
    public DbSet<Ticket> Tickets => Set<Ticket>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Organization>(e =>
        {
            e.ToTable("organizations");
            e.Property(x => x.Name).IsRequired();
            e.HasIndex(x => x.QrToken).IsUnique();
        });

        b.Entity<User>(e =>
        {
            e.ToTable("users");
            e.Property(x => x.Role).HasConversion<string>().IsRequired();
            e.HasIndex(x => x.Email).IsUnique();
            e.HasOne(x => x.Organization).WithMany(o => o.Users)
                .HasForeignKey(x => x.OrganizationId);
        });

        b.Entity<Service>(e =>
        {
            e.ToTable("services");
            e.HasIndex(x => new { x.OrganizationId, x.Name }).IsUnique();
            e.HasOne(x => x.Organization).WithMany(o => o.Services)
                .HasForeignKey(x => x.OrganizationId).IsRequired();
        });

        b.Entity<Counter>(e =>
        {
            e.ToTable("counters");
            e.HasIndex(x => new { x.ServiceId, x.Name }).IsUnique();
            e.HasOne(x => x.Service).WithMany(s => s.Counters)
                .HasForeignKey(x => x.ServiceId).IsRequired();
        });

        b.Entity<CounterAgent>(e =>
        {
            e.ToTable("counter_agents");
            e.HasOne(x => x.Counter).WithMany(c => c.CounterAgents)
                .HasForeignKey(x => x.CounterId).IsRequired();
            e.HasOne(x => x.Agent).WithMany(u => u.CounterAssignments)
                .HasForeignKey(x => x.AgentId).IsRequired();
        });

        b.Entity<Ticket>(e =>
        {
            e.ToTable("tickets");
            e.Property(x => x.Status).HasConversion<string>().IsRequired();
            e.HasIndex(x => new { x.ServiceId, x.TicketDate, x.Number }).IsUnique();
            e.HasOne(x => x.Service).WithMany(s => s.Tickets)
                .HasForeignKey(x => x.ServiceId).IsRequired();
            e.HasOne(x => x.Counter).WithMany(c => c.Tickets)
                .HasForeignKey(x => x.CounterId);
            e.HasOne(x => x.Agent).WithMany(u => u.Tickets)
                .HasForeignKey(x => x.AgentId);
        });
    }

    // Équivalent de @CreationTimestamp / @UpdateTimestamp
    public override int SaveChanges()
    {
        ApplyTimestamps();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        ApplyTimestamps();
        return base.SaveChangesAsync(ct);
    }

    private void ApplyTimestamps()
    {
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.State == EntityState.Added)
            {
                switch (entry.Entity)
                {
                    case AuditableEntity a: a.CreatedAt = now; a.UpdatedAt = now; break;
                    case Ticket t: t.CreatedAt = now; break;
                    case CounterAgent ca: ca.AssignedAt = now; break;
                }
            }
            else if (entry.State == EntityState.Modified && entry.Entity is AuditableEntity m)
            {
                m.UpdatedAt = now;
            }
        }
    }
}