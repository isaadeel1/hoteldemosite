using HotelBookingSystemAPI.Core.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingSystemAPI.Core.DataLayer;

public static class SeedData
{
    public const string RoleUser = "User";
    public const string RoleAdmin = "Admin";
    public const string DefaultAdminEmail = "admin@hotel.local";
    public const string DefaultAdminPassword = "Admin123!";

    public static async Task SeedAsync(BookingDbContext db, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        await SeedRolesAsync(roleManager);
        await SeedDefaultUserAsync(userManager);
        await SeedHotelsAndRoomsAsync(db);
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        foreach (var role in new[] { RoleUser, RoleAdmin })
        {
            if (await roleManager.RoleExistsAsync(role)) continue;
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    private static async Task SeedDefaultUserAsync(UserManager<ApplicationUser> userManager)
    {
        if (await userManager.FindByEmailAsync(DefaultAdminEmail) != null) return;

        var admin = new ApplicationUser { UserName = DefaultAdminEmail, Email = DefaultAdminEmail, EmailConfirmed = true };
        await userManager.CreateAsync(admin, DefaultAdminPassword);
        await userManager.AddToRolesAsync(admin, new[] { RoleUser, RoleAdmin });
    }

    private static async Task SeedHotelsAndRoomsAsync(BookingDbContext db)
    {
        // Add UK hotels only if not already present (migration may have inserted "Legacy Hotel")
        if (await db.Hotels.AnyAsync(h => h.City == "London")) return;

        var london = new Hotel { Name = "The Grand London", City = "London", Region = "Greater London", Postcode = "SW1A 1AA", Address = "1 Whitehall Place" };
        var manchester = new Hotel { Name = "Northern Quarter Hotel", City = "Manchester", Region = "North West England", Postcode = "M1 1AD", Address = "12 High Street" };
        var edinburgh = new Hotel { Name = "Royal Edinburgh", City = "Edinburgh", Region = "Scotland", Postcode = "EH1 2NG", Address = "5 Princes Street" };
        var birmingham = new Hotel { Name = "Birmingham Central", City = "Birmingham", Region = "West Midlands", Postcode = "B1 1AA", Address = "20 New Street" };

        db.Hotels.AddRange(london, manchester, edinburgh, birmingham);
        await db.SaveChangesAsync();

        db.Rooms.AddRange(
            new Room { HotelId = london.Id, Number = "101", RoomType = "Standard", PricePerNight = 120m },
            new Room { HotelId = london.Id, Number = "102", RoomType = "Standard", PricePerNight = 120m },
            new Room { HotelId = london.Id, Number = "201", RoomType = "Deluxe", PricePerNight = 195m },
            new Room { HotelId = manchester.Id, Number = "101", RoomType = "Standard", PricePerNight = 85m },
            new Room { HotelId = manchester.Id, Number = "102", RoomType = "Standard", PricePerNight = 85m },
            new Room { HotelId = manchester.Id, Number = "201", RoomType = "Superior", PricePerNight = 110m },
            new Room { HotelId = edinburgh.Id, Number = "101", RoomType = "Standard", PricePerNight = 99m },
            new Room { HotelId = edinburgh.Id, Number = "201", RoomType = "Castle View", PricePerNight = 149m },
            new Room { HotelId = birmingham.Id, Number = "101", RoomType = "Standard", PricePerNight = 75m },
            new Room { HotelId = birmingham.Id, Number = "102", RoomType = "Standard", PricePerNight = 75m });
        await db.SaveChangesAsync();
    }
}
