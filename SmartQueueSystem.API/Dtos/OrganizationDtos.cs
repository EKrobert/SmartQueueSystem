using System.ComponentModel.DataAnnotations;
using SmartQueue.API.Models;

namespace SmartQueue.API.Dtos;

public record OrganizationCreateRequest(
    [Required] string Name,
    string? Address,
    [Required] string AdminName,
    [Required, EmailAddress] string AdminEmail,
    [Required, MinLength(8)] string AdminPassword);

public record OrganizationInfoRequest(
    [Required] string Name,
    string? Address);

public record OrganizationUpdateRequest(
    [Required] string Name,
    string? Address,
    bool? Active);

public record OrganizationResponse(
    long Id, string Name, string? Address, bool Active, string QrToken,
    DateTime CreatedAt, DateTime UpdatedAt)
{
    public static OrganizationResponse From(Organization o) => new(
        o.Id, o.Name, o.Address, o.Active, o.QrToken, o.CreatedAt, o.UpdatedAt);
}