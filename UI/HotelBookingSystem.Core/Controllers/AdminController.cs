using HotelBookingSystem.Core.Models;
using HotelBookingSystem.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingSystem.Core.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly IBookingService _bookingService;

    public AdminController(IBookingService bookingService) => _bookingService = bookingService;

    public async Task<IActionResult> Dashboard(CancellationToken cancellationToken)
    {
        var today = DateTime.Today;
        var bookings = (await _bookingService.GetBookingsAsync(cancellationToken)).ToList();
        var rooms = (await _bookingService.GetRoomsAsync(cancellationToken)).ToList();
        var totalRooms = rooms.Count;

        var roomsOccupiedToday = bookings
            .Where(b => b.CheckInDate <= today && b.CheckOutDate >= today)
            .Select(b => b.RoomId)
            .Distinct()
            .Count();
        var occupancyPercent = totalRooms > 0 ? Math.Round(roomsOccupiedToday * 100.0 / totalRooms, 0) : 0;

        var todayCheckIns = bookings.Count(b => b.CheckInDate == today);
        var todayCheckOuts = bookings.Count(b => b.CheckOutDate == today);

        var recentBookings = bookings
            .OrderByDescending(b => b.CheckInDate)
            .Take(10)
            .ToList();

        ViewBag.TotalRooms = totalRooms;
        ViewBag.OccupancyPercent = (int)occupancyPercent;
        ViewBag.RoomsOccupiedToday = roomsOccupiedToday;
        ViewBag.TodayCheckIns = todayCheckIns;
        ViewBag.TodayCheckOuts = todayCheckOuts;
        ViewBag.TotalBookings = bookings.Count;
        ViewBag.UpcomingBookings = bookings.Count(b => b.CheckInDate >= today);

        return View(recentBookings);
    }

    public async Task<IActionResult> Bookings(CancellationToken cancellationToken)
    {
        var bookings = await _bookingService.GetBookingsAsync(cancellationToken);
        return View(bookings.OrderByDescending(b => b.CheckInDate).ToList());
    }

    public async Task<IActionResult> Rooms(CancellationToken cancellationToken)
    {
        var today = DateTime.Today;
        var rooms = (await _bookingService.GetRoomsAsync(cancellationToken)).ToList();
        var bookings = await _bookingService.GetBookingsAsync(cancellationToken);
        var occupiedRoomIds = bookings
            .Where(b => b.CheckInDate <= today && b.CheckOutDate >= today)
            .Select(b => b.RoomId)
            .ToHashSet();

        ViewBag.OccupiedRoomIds = occupiedRoomIds;
        return View(rooms);
    }
}
