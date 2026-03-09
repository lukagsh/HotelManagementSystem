using HMS.Application.DTOs.Reservation;
using HMS.Application.Interfaces;
using HMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HMS.Infrastructure.Services;

public class ReservationService : IReservationService
{
    private readonly IRepository<Reservation> _reservationRepo;
    private readonly IRepository<Room> _roomRepo;

    public ReservationService(
        IRepository<Reservation> reservationRepo,
        IRepository<Room> roomRepo)
    {
        _reservationRepo = reservationRepo;
        _roomRepo = roomRepo;
    }

    public async Task<ReservationResponseDto> CreateAsync(string guestId, ReservationCreateDto dto)
    {
        var today = DateTime.UtcNow.Date;

        if (dto.CheckInDate.Date < today)
            throw new ArgumentException("CheckIn cannot be in the past");
        if (dto.CheckOutDate <= dto.CheckInDate)
            throw new ArgumentException("CheckOut must be after CheckIn");

        foreach (var roomId in dto.RoomIds)
        {
            _ = await _roomRepo.GetByIdAsync(roomId)
                ?? throw new KeyNotFoundException($"Room {roomId} not found");

            var isBooked = await _reservationRepo.Query()
                .Include(r => r.ReservationRooms)
                .AnyAsync(r =>
                    r.ReservationRooms.Any(rr => rr.RoomId == roomId) &&
                    r.CheckInDate < dto.CheckOutDate &&
                    r.CheckOutDate > dto.CheckInDate);

            if (isBooked)
                throw new InvalidOperationException($"Room {roomId} is not available");
        }

        var reservation = new Reservation
        {
            CheckInDate = dto.CheckInDate,
            CheckOutDate = dto.CheckOutDate,
            GuestId = guestId,
            ReservationRooms = dto.RoomIds
                .Select(rid => new ReservationRoom { RoomId = rid })
                .ToList()
        };

        await _reservationRepo.AddAsync(reservation);
        await _reservationRepo.SaveChangesAsync();
        return MapToDto(reservation);
    }

    public async Task<ReservationResponseDto> UpdateAsync(
        int reservationId, string guestId, ReservationUpdateDto dto)
    {
        var reservation = await _reservationRepo.Query()
            .Include(r => r.ReservationRooms)
            .FirstOrDefaultAsync(r => r.Id == reservationId)
            ?? throw new KeyNotFoundException("Reservation not found");

        if (reservation.GuestId != guestId)
            throw new UnauthorizedAccessException("Not your reservation");

        if (dto.CheckOutDate <= dto.CheckInDate)
            throw new ArgumentException("CheckOut must be after CheckIn");

        var roomIds = reservation.ReservationRooms.Select(rr => rr.RoomId).ToList();
        var hasConflict = await _reservationRepo.Query()
            .Include(r => r.ReservationRooms)
            .AnyAsync(r =>
                r.Id != reservationId &&
                r.ReservationRooms.Any(rr => roomIds.Contains(rr.RoomId)) &&
                r.CheckInDate < dto.CheckOutDate &&
                r.CheckOutDate > dto.CheckInDate);

        if (hasConflict)
            throw new InvalidOperationException("Date conflict with another reservation");

        reservation.CheckInDate = dto.CheckInDate;
        reservation.CheckOutDate = dto.CheckOutDate;

        _reservationRepo.Update(reservation);
        await _reservationRepo.SaveChangesAsync();
        return MapToDto(reservation);
    }

    public async Task CancelAsync(int reservationId, string guestId)
    {
        var reservation = await _reservationRepo.GetByIdAsync(reservationId)
            ?? throw new KeyNotFoundException("Reservation not found");

        if (reservation.GuestId != guestId)
            throw new UnauthorizedAccessException("Not your reservation");

        _reservationRepo.Remove(reservation);
        await _reservationRepo.SaveChangesAsync();
    }

    public async Task<IEnumerable<ReservationResponseDto>> SearchAsync(
        int? hotelId, string? guestId, int? roomId,
        DateTime? from, DateTime? to, bool? activeOnly)
    {
        var query = _reservationRepo.Query()
            .Include(r => r.ReservationRooms)
            .ThenInclude(rr => rr.Room)
            .AsQueryable();

        if (guestId != null)
            query = query.Where(r => r.GuestId == guestId);
        if (roomId.HasValue)
            query = query.Where(r => r.ReservationRooms.Any(rr => rr.RoomId == roomId));
        if (hotelId.HasValue)
            query = query.Where(r => r.ReservationRooms.Any(rr => rr.Room.HotelId == hotelId));
        if (from.HasValue)
            query = query.Where(r => r.CheckInDate >= from.Value);
        if (to.HasValue)
            query = query.Where(r => r.CheckOutDate <= to.Value);
        if (activeOnly == true)
            query = query.Where(r => r.CheckOutDate >= DateTime.UtcNow.Date);

        var results = await query.ToListAsync();
        return results.Select(MapToDto);
    }

    private static ReservationResponseDto MapToDto(Reservation r) => new()
    {
        Id = r.Id,
        CheckInDate = r.CheckInDate,
        CheckOutDate = r.CheckOutDate,
        GuestId = r.GuestId,
        RoomIds = r.ReservationRooms.Select(rr => rr.RoomId).ToList()
    };
}