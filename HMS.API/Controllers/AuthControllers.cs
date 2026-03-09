using HMS.Application.Common;
using HMS.Application.DTOs.Auth;
using HMS.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HMS.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> RegisterGuest([FromBody] RegisterGuestDto dto)
    {
        var result = await _authService.RegisterGuestAsync(dto);
        return Ok(ApiResponse<AuthResponseDto>.Ok(result, "Registration successful"));
    }

    [HttpPost("register-manager")]
    public async Task<IActionResult> RegisterManager([FromBody] RegisterManagerDto dto)
    {
        var result = await _authService.RegisterManagerAsync(dto);
        return Ok(ApiResponse<AuthResponseDto>.Ok(result, "Manager registered successfully"));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] Login dto)
    {
        var result = await _authService.LoginAsync(dto);
        return Ok(ApiResponse<AuthResponseDto>.Ok(result, "Login successful"));
    }
}