namespace HMS.Application.DTOs.Reservation;

public class ReservationCreateDto
{
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public List<int> RoomIds { get; set; } = new();
}