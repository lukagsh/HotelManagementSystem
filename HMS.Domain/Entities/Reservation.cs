namespace HMS.Domain.Entities;

public class Reservation
{
    public int Id { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public string GuestId { get; set; } = string.Empty;

    public Guest Guest { get; set; } = null!;
    public ICollection<ReservationRoom> ReservationRooms { get; set; } = new List<ReservationRoom>();
}