using HMS.Application.DTOs.Hotel;
using HMS.Application.Interfaces;
using HMS.Domain.Entities;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace HMS.Infrastructure.Services;

public class HotelService : IHotelService
{
    private readonly IRepository<Hotel> _hotelRepo;
    private readonly IRepository<Reservation> _reservationRepo;

    public HotelService(
        IRepository<Hotel> hotelRepo,
        IRepository<Reservation> reservationRepo)
    {
        _hotelRepo = hotelRepo;
        _reservationRepo = reservationRepo;
    }

    public async Task<IEnumerable<HotelResponseDto>> GetAllAsync(
        string? country, string? city, int? rating)
    {
        var query = _hotelRepo.Query();

        if (!string.IsNullOrEmpty(country))
            query = query.Where(h => h.Country.ToLower() == country.ToLower());
        if (!string.IsNullOrEmpty(city))
            query = query.Where(h => h.City.ToLower() == city.ToLower());
        if (rating.HasValue)
            query = query.Where(h => h.Rating == rating.Value);

        var hotels = await query.ToListAsync();
        return hotels.Adapt<IEnumerable<HotelResponseDto>>();
    }

    public async Task<HotelResponseDto?> GetByIdAsync(int id)
    {
        var hotel = await _hotelRepo.GetByIdAsync(id);
        return hotel?.Adapt<HotelResponseDto>();
    }

    public async Task<HotelResponseDto> CreateAsync(HotelCreateDto dto)
    {
        if (dto.Rating is < 1 or > 5)
            throw new ArgumentException("Rating must be between 1 and 5");

        var hotel = dto.Adapt<Hotel>();
        await _hotelRepo.AddAsync(hotel);
        await _hotelRepo.SaveChangesAsync();
        return hotel.Adapt<HotelResponseDto>();
    }

    public async Task<HotelResponseDto> UpdateAsync(int id, HotelUpdateDto dto)
    {
        var hotel = await _hotelRepo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Hotel {id} not found");

        if (dto.Rating is < 1 or > 5)
            throw new ArgumentException("Rating must be between 1 and 5");

        hotel.Name = dto.Name;
        hotel.Address = dto.Address;
        hotel.Rating = dto.Rating;

        _hotelRepo.Update(hotel);
        await _hotelRepo.SaveChangesAsync();
        return hotel.Adapt<HotelResponseDto>();
    }

    public async Task DeleteAsync(int id)
    {
        var hotel = await _hotelRepo.Query()
            .Include(h => h.Rooms)
            .FirstOrDefaultAsync(h => h.Id == id)
            ?? throw new KeyNotFoundException($"Hotel {id} not found");

        if (hotel.Rooms.Any())
            throw new InvalidOperationException("Hotel has rooms");

        var today = DateTime.UtcNow.Date;
        var hasActive = await _reservationRepo.Query()
            .Include(r => r.ReservationRooms)
            .ThenInclude(rr => rr.Room)
            .AnyAsync(r =>
                r.ReservationRooms.Any(rr => rr.Room.HotelId == id) &&
                r.CheckOutDate >= today);

        if (hasActive)
            throw new InvalidOperationException("Hotel has active reservations");

        _hotelRepo.Remove(hotel);
        await _hotelRepo.SaveChangesAsync();
    }
}