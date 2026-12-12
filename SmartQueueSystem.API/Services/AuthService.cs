using Microsoft.EntityFrameworkCore;
using SmartQueue.API.Data;
using SmartQueue.API.Dtos;
using SmartQueue.API.Exceptions;

namespace SmartQueue.API.Services;

public class AuthService(AppDbContext db, JwtService jwt)
{
    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var user = await db.Users.Include(u => u.Organization)
            .FirstOrDefaultAsync(u => u.Email == email);

        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            throw Errors.Unauthorized("Email ou mot de passe incorrect");

        // Mot de passe correct mais compte (ou organisation) désactivé
        if (!user.Active || (user.Organization is not null && !user.Organization.Active))
            throw Errors.Forbidden("Ce compte est désactivé");

        return new AuthResponse(jwt.GenerateToken(user), UserResponse.From(user));
    }
}