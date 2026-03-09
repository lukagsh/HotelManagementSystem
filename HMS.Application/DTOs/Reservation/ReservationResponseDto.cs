namespace HMS.Application.DTOs.Reservation;

public class ReservationResponseDto
{
    public int Id { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public string GuestId { get; set; } = string.Empty;
    public List<int> RoomIds { get; set; } = new();
}