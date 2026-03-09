using HMS.Application.Common;
using HMS.Application.DTOs.Hotel;
using HMS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HMS.API.Controllers;

[ApiController]
[Route("api/hotels")]
public class HotelsController : ControllerBase
{
    private readonly IHotelService _hotelService;

    public HotelsController(IHotelService hotelService)
    {
        _hotelService = hotelService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? country,
        [FromQuery] string? city,
        [FromQuery] int? rating)
    {
        var hotels = await _hotelService.GetAllAsync(country, city, rating);
        return Ok(ApiResponse<IEnumerable<HotelResponseDto>>.Ok(hotels));
    }

    [HttpGet("{hotelId}")]
    public async Task<IActionResult> GetById(int hotelId)
    {
        var hotel = await _hotelService.GetByIdAsync(hotelId);
        if (hotel == null)
            return NotFound(ApiResponse<object>.Fail("Hotel not found"));
        return Ok(ApiResponse<HotelResponseDto>.Ok(hotel));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] HotelCreateDto dto)
    {
        var hotel = await _hotelService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById),
            new { hotelId = hotel.Id },
            ApiResponse<HotelResponseDto>.Ok(hotel, "Hotel created"));
    }

    [HttpPut("{hotelId}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Update(int hotelId, [FromBody] HotelUpdateDto dto)
    {
        var hotel = await _hotelService.UpdateAsync(hotelId, dto);
        return Ok(ApiResponse<HotelResponseDto>.Ok(hotel, "Hotel updated"));
    }

    [HttpDelete("{hotelId}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int hotelId)
    {
        await _hotelService.DeleteAsync(hotelId);
        return Ok(ApiResponse<object>.Ok(null!, "Hotel deleted"));
    }
}