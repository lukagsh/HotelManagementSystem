using HMS.Application.DTOs.Reservation;

namespace HMS.Application.Interfaces;

public interface IReservationService
{
    Task<ReservationResponseDto> CreateAsync(string guestId, ReservationCreateDto dto);
    Task<ReservationResponseDto> UpdateAsync(int reservationId, string guestId, ReservationUpdateDto dto);
    Task CancelAsync(int reservationId, string guestId);
    Task<IEnumerable<ReservationResponseDto>> SearchAsync(
        int? hotelId, string? guestId, int? roomId,
        DateTime? from, DateTime? to, bool? activeOnly);
}
