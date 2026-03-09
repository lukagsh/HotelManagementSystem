using HMS.Application.DTOs.Hotel;

namespace HMS.Application.Interfaces;

public interface IHotelService
{
    Task<IEnumerable<HotelResponseDto>> GetAllAsync(string? country, string? city, int? rating);
    Task<HotelResponseDto?> GetByIdAsync(int id);
    Task<HotelResponseDto> CreateAsync(HotelCreateDto dto);
    Task<HotelResponseDto> UpdateAsync(int id, HotelUpdateDto dto);
    Task DeleteAsync(int id);
}