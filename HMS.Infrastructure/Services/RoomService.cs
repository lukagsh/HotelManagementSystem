using HMS.Application.DTOs.Room;
using HMS.Application.Interfaces;
using HMS.Domain.Entities;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace HMS.Infrastructure.Services;

public class RoomService : IRoomService
{
    private readonly IRepository<Room> _roomRepo;
    private readonly IRepository<Hotel> _hotelRepo;

    public RoomService(
        IRepository<Room> roomRepo,
        IRepository<Hotel> hotelRepo)
    {
        _roomRepo = roomRepo;
        _hotelRepo = hotelRepo;
    }

    public async Task<RoomResponseDto> AddRoomAsync(int hotelId, RoomCreateDto dto)
    {
        _ = await _hotelRepo.GetByIdAsync(hotelId)
            ?? throw new KeyNotFoundException($"Hotel {hotelId} not found");

        if (dto.Price <= 0)
            throw new ArgumentException("Price must be greater than 0");

        var room = dto.Adapt<Room>();
        room.HotelId = hotelId;

        await _roomRepo.AddAsync(room);
        await _roomRepo.SaveChangesAsync();
        return room.Adapt<RoomResponseDto>();
    }

    public async Task<RoomResponseDto?> GetByIdAsync(int hotelId, int roomId)
    {
        var room = await _roomRepo.Query()
            .FirstOrDefaultAsync(r => r.Id == roomId && r.HotelId == hotelId);
        return room?.Adapt<RoomResponseDto>();
    }

    public async Task<RoomResponseDto> UpdateAsync(int hotelId, int roomId, RoomUpdateDto dto)
    {
        var room = await _roomRepo.Query()
            .FirstOrDefaultAsync(r => r.Id == roomId && r.HotelId == hotelId)
            ?? throw new KeyNotFoundException("Room not found");

        if (dto.Price <= 0)
            throw new ArgumentException("Price must be greater than 0");

        room.Name = dto.Name;
        room.Price = dto.Price;

        _roomRepo.Update(room);
        await _roomRepo.SaveChangesAsync();
        return room.Adapt<RoomResponseDto>();
    }

    public async Task DeleteAsync(int hotelId, int roomId)
    {
        var room = await _roomRepo.Query()
            .Include(r => r.ReservationRooms)
            .ThenInclude(rr => rr.Reservation)
            .FirstOrDefaultAsync(r => r.Id == roomId && r.HotelId == hotelId)
            ?? throw new KeyNotFoundException("Room not found");

        var today = DateTime.UtcNow.Date;
        var hasActive = room.ReservationRooms
            .Any(rr => rr.Reservation.CheckOutDate >= today);

        if (hasActive)
            throw new InvalidOperationException("Cannot delete room with active reservations");

        _roomRepo.Remove(room);
        await _roomRepo.SaveChangesAsync();
    }

    public async Task<IEnumerable<RoomResponseDto>> SearchAsync(int hotelId, RoomFilterDto filter)
    {
        var query = _roomRepo.Query()
            .Include(r => r.ReservationRooms)
            .ThenInclude(rr => rr.Reservation)
            .Where(r => r.HotelId == hotelId);

        if (filter.MinPrice.HasValue)
            query = query.Where(r => r.Price >= filter.MinPrice);
        if (filter.MaxPrice.HasValue)
            query = query.Where(r => r.Price <= filter.MaxPrice);

        if (filter.CheckIn.HasValue && filter.CheckOut.HasValue)
        {
            var checkIn = filter.CheckIn.Value;
            var checkOut = filter.CheckOut.Value;
            query = query.Where(r =>
                !r.ReservationRooms.Any(rr =>
                    rr.Reservation.CheckInDate < checkOut &&
                    rr.Reservation.CheckOutDate > checkIn));
        }

        var rooms = await query.ToListAsync();
        return rooms.Adapt<IEnumerable<RoomResponseDto>>();
    }
}