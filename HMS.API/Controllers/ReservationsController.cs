using HMS.Application.Common;
using HMS.Application.DTOs.Reservation;
using HMS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HMS.API.Controllers;

[ApiController]
[Route("api/hotels/{hotelId}/reservations")]
[Authorize]
public class ReservationsController : ControllerBase
{
    private readonly IReservationService _reservationService;

    public ReservationsController(IReservationService reservationService)
    {
        _reservationService = reservationService;
    }

    private string CurrentUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new UnauthorizedAccessException("Not authenticated");

    [HttpPost]
    [Authorize(Roles = "Guest")]
    public async Task<IActionResult> Create(int hotelId, [FromBody] ReservationCreateDto dto)
    {
        var result = await _reservationService.CreateAsync(CurrentUserId, dto);
        return Ok(ApiResponse<ReservationResponseDto>.Ok(result, "Reservation created"));
    }

    [HttpPut("{reservationId}")]
    public async Task<IActionResult> Update(
        int hotelId,
        int reservationId,
        [FromBody] ReservationUpdateDto dto)
    {
        var result = await _reservationService.UpdateAsync(reservationId, CurrentUserId, dto);
        return Ok(ApiResponse<ReservationResponseDto>.Ok(result, "Reservation updated"));
    }

    [HttpDelete("{reservationId}")]
    public async Task<IActionResult> Cancel(int hotelId, int reservationId)
    {
        await _reservationService.CancelAsync(reservationId, CurrentUserId);
        return Ok(ApiResponse<object>.Ok(null!, "Reservation cancelled"));
    }

    [HttpGet]
    public async Task<IActionResult> Search(
        int hotelId,
        [FromQuery] string? guestId,
        [FromQuery] int? roomId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] bool? activeOnly)
    {
        var results = await _reservationService.SearchAsync(
            hotelId, guestId, roomId, from, to, activeOnly);
        return Ok(ApiResponse<IEnumerable<ReservationResponseDto>>.Ok(results));
    }
}