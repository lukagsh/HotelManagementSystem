using HMS.Application.DTOs.Auth;

namespace HMS.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterGuestAsync(RegisterGuestDto dto);
    Task<AuthResponseDto> RegisterManagerAsync(RegisterManagerDto dto);
    Task<AuthResponseDto> LoginAsync(Login dto);
}