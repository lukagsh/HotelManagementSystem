using HMS.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HMS.Infrastructure.Data;

public class HmsDbContext : IdentityDbContext<Guest>
{
    public HmsDbContext(DbContextOptions<HmsDbContext> options) : base(options) { }

    public DbSet<Hotel> Hotels => Set<Hotel>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Manager> Managers => Set<Manager>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<ReservationRoom> ReservationRooms => Set<ReservationRoom>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ReservationRoom>()
            .HasKey(rr => new { rr.ReservationId, rr.RoomId });

        builder.Entity<Room>()
            .HasOne(r => r.Hotel)
            .WithMany(h => h.Rooms)
            .HasForeignKey(r => r.HotelId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Manager>()
            .HasOne(m => m.Hotel)
            .WithMany(h => h.Managers)
            .HasForeignKey(m => m.HotelId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Reservation>()
            .HasOne(r => r.Guest)
            .WithMany(g => g.Reservations)
            .HasForeignKey(r => r.GuestId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Room>()
            .Property(r => r.Price)
            .HasColumnType("decimal(18,2)");

        builder.Entity<Manager>()
            .HasIndex(m => m.PersonalNumber).IsUnique();

        builder.Entity<Guest>()
            .HasIndex(g => g.PersonalNumber).IsUnique();

        builder.Entity<Hotel>().HasData(
            new Hotel
            {
                Id = 1,
                Name = "New Hotel",
                Rating = 5,
                Country = "Georgia",
                City = "Mestia",
                Address = "Goshteliani 21"
            }
        );
    }
}