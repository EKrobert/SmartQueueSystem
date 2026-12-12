using System.ComponentModel.DataAnnotations;
using SmartQueue.API.Enums;
using SmartQueue.API.Models;

namespace SmartQueue.API.Dtos;

public record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required] string Password);

public record AuthResponse(string Token, UserResponse User);

public record UserCreateRequest(
    [Required] string Name,
    [Required, EmailAddress] string Email,
    [Required, MinLength(8)] string Password,
    [Required] Role? Role);

public record UserUpdateRequest(
    [Required] string Name,
    bool? Active);

public record UserResponse(
    long Id, string Name, string Email, Role Role, bool Active,
    long? OrganizationId, DateTime CreatedAt, DateTime UpdatedAt)
{
    public static UserResponse From(User u) => new(
        u.Id, u.Name, u.Email, u.Role, u.Active,
        u.OrganizationId, u.CreatedAt, u.UpdatedAt);
}