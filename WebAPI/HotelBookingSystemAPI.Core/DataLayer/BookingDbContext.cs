using HotelBookingSystemAPI.Core.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingSystemAPI.Core.DataLayer;

public class BookingDbContext : IdentityDbContext<ApplicationUser>
{
    public BookingDbContext(DbContextOptions<BookingDbContext> options) : base(options) { }

    public DbSet<Hotel> Hotels => Set<Hotel>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Hotel>(e =>
        {
            e.HasKey(h => h.Id);
            e.Property(h => h.Name).HasMaxLength(200);
            e.Property(h => h.City).HasMaxLength(100);
            e.Property(h => h.Region).HasMaxLength(100);
            e.Property(h => h.Postcode).HasMaxLength(20);
            e.Property(h => h.Address).HasMaxLength(500);
        });

        modelBuilder.Entity<Room>(e =>
        {
            e.HasKey(r => r.Id);
            e.Property(r => r.Number).HasMaxLength(20);
            e.Property(r => r.RoomType).HasMaxLength(50);
            e.Property(r => r.PricePerNight).HasPrecision(18, 2);
            e.HasOne(r => r.Hotel)
                .WithMany(h => h.Rooms)
                .HasForeignKey(r => r.HotelId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Booking>(e =>
        {
            e.HasKey(b => b.Id);
            e.Property(b => b.GuestName).HasMaxLength(200);
            e.Property(b => b.GuestEmail).HasMaxLength(256);
            e.HasOne(b => b.Room)
                .WithMany(r => r.Bookings)
                .HasForeignKey(b => b.RoomId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
