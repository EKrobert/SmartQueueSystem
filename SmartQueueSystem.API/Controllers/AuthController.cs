using Microsoft.AspNetCore.Mvc;
using SmartQueue.API.Dtos;
using SmartQueue.API.Services;

namespace SmartQueue.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(AuthService authService) : ControllerBase
{
    [HttpPost("login")]
    public Task<AuthResponse> Login(LoginRequest request) => authService.LoginAsync(request);
}