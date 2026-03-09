using HMS.Application.DTOs.Room;

namespace HMS.Application.Interfaces;

public interface IRoomService
{
    Task<RoomResponseDto> AddRoomAsync(int hotelId, RoomCreateDto dto);
    Task<RoomResponseDto?> GetByIdAsync(int hotelId, int roomId);
    Task<RoomResponseDto> UpdateAsync(int hotelId, int roomId, RoomUpdateDto dto);
    Task DeleteAsync(int hotelId, int roomId);
    Task<IEnumerable<RoomResponseDto>> SearchAsync(int hotelId, RoomFilterDto filter);
}