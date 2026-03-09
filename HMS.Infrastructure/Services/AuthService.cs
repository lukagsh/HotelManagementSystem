using HMS.Application.DTOs.Auth;
using HMS.Application.Interfaces;
using HMS.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace HMS.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<Guest> _guestManager;
    private readonly UserManager<Manager> _managerManager;
    private readonly IConfiguration _config;
    private readonly IRepository<Hotel> _hotelRepo;

    public AuthService(
        UserManager<Guest> guestManager,
        UserManager<Manager> managerManager,
        IConfiguration config,
        IRepository<Hotel> hotelRepo)
    {
        _guestManager = guestManager;
        _managerManager = managerManager;
        _config = config;
        _hotelRepo = hotelRepo;
    }

    public async Task<AuthResponseDto> RegisterGuestAsync(RegisterGuestDto dto)
    {
        var existing = await _guestManager.FindByEmailAsync(dto.Email);
        if (existing != null)
            throw new InvalidOperationException("Email already in use");

        var guest = new Guest
        {
            UserName = dto.Email,
            Email = dto.Email,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            PersonalNumber = dto.PersonalNumber,
            PhoneNumber = dto.PhoneNumber
        };

        var result = await _guestManager.CreateAsync(guest, dto.Password);
        if (!result.Succeeded)
            throw new InvalidOperationException(
                string.Join(", ", result.Errors.Select(e => e.Description)));

        await _guestManager.AddToRoleAsync(guest, "Guest");

        return new AuthResponseDto
        {
            Token = GenerateToken(guest.Id, guest.Email!, "Guest"),
            Email = guest.Email!,
            Role = "Guest"
        };
    }

    public async Task<AuthResponseDto> RegisterManagerAsync(RegisterManagerDto dto)
    {
        _ = await _hotelRepo.GetByIdAsync(dto.HotelId)
            ?? throw new KeyNotFoundException("Hotel not found");

        var manager = new Manager
        {
            UserName = dto.Email,
            Email = dto.Email,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            PersonalNumber = dto.PersonalNumber,
            PhoneNumber = dto.PhoneNumber,
            HotelId = dto.HotelId
        };

        var result = await _managerManager.CreateAsync(manager, dto.Password);
        if (!result.Succeeded)
            throw new InvalidOperationException(
                string.Join(", ", result.Errors.Select(e => e.Description)));

        await _managerManager.AddToRoleAsync(manager, "Manager");

        return new AuthResponseDto
        {
            Token = GenerateToken(manager.Id, manager.Email!, "Manager"),
            Email = manager.Email!,
            Role = "Manager"
        };
    }

    public async Task<AuthResponseDto> LoginAsync(Login dto)
    {
        var guest = await _guestManager.FindByEmailAsync(dto.Email);
        if (guest != null)
        {
            if (!await _guestManager.CheckPasswordAsync(guest, dto.Password))
                throw new UnauthorizedAccessException("Invalid credentials");

            var roles = await _guestManager.GetRolesAsync(guest);
            var role = roles.FirstOrDefault() ?? "Guest";

            return new AuthResponseDto
            {
                Token = GenerateToken(guest.Id, guest.Email!, role),
                Email = guest.Email!,
                Role = role
            };
        }

        var manager = await _managerManager.FindByEmailAsync(dto.Email);
        if (manager != null)
        {
            if (!await _managerManager.CheckPasswordAsync(manager, dto.Password))
                throw new UnauthorizedAccessException("Invalid credentials");

            return new AuthResponseDto
            {
                Token = GenerateToken(manager.Id, manager.Email!, "Manager"),
                Email = manager.Email!,
                Role = "Manager"
            };
        }

        throw new UnauthorizedAccessException("User not found");
    }

    private string GenerateToken(string userId, string email, string role)
    {
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, userId),
            new Claim(JwtRegisteredClaimNames.Email, email),
            new Claim(ClaimTypes.Role, role),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(24),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}