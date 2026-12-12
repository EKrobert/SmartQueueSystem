using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SmartQueue.API.Configuration;
using SmartQueue.API.Models;

namespace SmartQueue.API.Services;

public class JwtService(IOptions<JwtSettings> options)
{
    private readonly JwtSettings _s = options.Value;

    public string GenerateToken(User user)
    {
        var key = new SymmetricSecurityKey(Convert.FromBase64String(_s.Secret));
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new("role", user.Role.ToString())
        };
        if (user.OrganizationId is not null)
            claims.Add(new Claim("orgId", user.OrganizationId.Value.ToString()));

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddMilliseconds(_s.ExpirationMs),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}