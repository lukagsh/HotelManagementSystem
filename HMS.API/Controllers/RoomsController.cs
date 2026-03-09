using HMS.Application.Common;
using HMS.Application.DTOs.Room;
using HMS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HMS.API.Controllers;

[ApiController]
[Route("api/hotels/{hotelId}/rooms")]
public class RoomsController : ControllerBase
{
    private readonly IRoomService _roomService;

    public RoomsController(IRoomService roomService)
    {
        _roomService = roomService;
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> AddRoom(int hotelId, [FromBody] RoomCreateDto dto)
    {
        var room = await _roomService.AddRoomAsync(hotelId, dto);
        return CreatedAtAction(nameof(GetRoom),
            new { hotelId, roomId = room.Id },
            ApiResponse<RoomResponseDto>.Ok(room));
    }

    [HttpGet("{roomId}")]
    public async Task<IActionResult> GetRoom(int hotelId, int roomId)
    {
        var room = await _roomService.GetByIdAsync(hotelId, roomId);
        if (room == null)
            return NotFound(ApiResponse<object>.Fail("Room not found"));
        return Ok(ApiResponse<RoomResponseDto>.Ok(room));
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search(int hotelId, [FromQuery] RoomFilterDto filter)
    {
        var rooms = await _roomService.SearchAsync(hotelId, filter);
        return Ok(ApiResponse<IEnumerable<RoomResponseDto>>.Ok(rooms));
    }

    [HttpPut("{roomId}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Update(int hotelId, int roomId, [FromBody] RoomUpdateDto dto)
    {
        var room = await _roomService.UpdateAsync(hotelId, roomId, dto);
        return Ok(ApiResponse<RoomResponseDto>.Ok(room, "Room updated"));
    }

    [HttpDelete("{roomId}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Delete(int hotelId, int roomId)
    {
        await _roomService.DeleteAsync(hotelId, roomId);
        return Ok(ApiResponse<object>.Ok(null!, "Room deleted"));
    }
}