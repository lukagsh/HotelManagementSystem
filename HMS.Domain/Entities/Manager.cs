using Microsoft.AspNetCore.Identity;

namespace HMS.Domain.Entities;

public class Manager : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PersonalNumber { get; set; } = string.Empty;
    public int HotelId { get; set; }

    public Hotel Hotel { get; set; } = null!;
}