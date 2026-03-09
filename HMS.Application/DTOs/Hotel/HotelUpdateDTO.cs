namespace HMS.Application.DTOs.Hotel;

public class HotelUpdateDto
{
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public int Rating { get; set; }
}