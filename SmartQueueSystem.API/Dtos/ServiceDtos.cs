using System.ComponentModel.DataAnnotations;
using SmartQueue.API.Models;

namespace SmartQueue.API.Dtos;

public record ServiceRequest(
    [Required] string Name,
    string? Description,
    bool? Active)
{
    // Équivalent du constructeur compact Java (active = true par défaut)
    public bool IsActive => Active ?? true;
}

public record ServiceResponse(
    long Id, string Name, string? Description, bool Active, long OrganizationId,
    DateTime CreatedAt, DateTime UpdatedAt)
{
    public static ServiceResponse From(Service s) => new(
        s.Id, s.Name, s.Description, s.Active, s.OrganizationId, s.CreatedAt, s.UpdatedAt);
}