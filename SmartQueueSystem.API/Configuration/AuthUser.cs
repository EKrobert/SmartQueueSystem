using System.Security.Claims;
using SmartQueue.API.Enums;

namespace SmartQueue.API.Configuration;

public record AuthUser(long Id, long? OrganizationId, Role Role)
{
    public long OrgId => OrganizationId ?? throw new InvalidOperationException("Pas d'organisation");
}

public static class ClaimsExtensions
{
    public static AuthUser ToAuthUser(this ClaimsPrincipal p) => new(
        long.Parse(p.FindFirstValue("sub")!),
        long.TryParse(p.FindFirstValue("orgId"), out var o) ? o : (long?)null,
        Enum.Parse<Role>(p.FindFirstValue("role")!));
}