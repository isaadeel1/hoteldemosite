using System.ComponentModel.DataAnnotations;
using HotelBookingSystem.Core.Models;
using HotelBookingSystem.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingSystem.Core.Controllers;

[Authorize]
public class BookingsController : Controller
{
    private readonly IBookingService _bookingService;

    public BookingsController(IBookingService bookingService) => _bookingService = bookingService;

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var bookings = await _bookingService.GetBookingsAsync(cancellationToken);
        return View(bookings);
    }

    [HttpGet]
    public async Task<IActionResult> Create(int? roomId, DateTime? checkIn, DateTime? checkOut, CancellationToken cancellationToken)
    {
        if (!roomId.HasValue)
        {
            TempData["Message"] = "Select a room from a hotel to make a booking.";
            return RedirectToAction("Index", "Home");
        }

        var room = await _bookingService.GetRoomByIdAsync(roomId.Value, cancellationToken);
        if (room is null) return NotFound();

        ViewBag.Room = room;
        var model = new CreateBookingViewModel
        {
            RoomId = roomId.Value,
            CheckInDate = checkIn ?? DateTime.Today,
            CheckOutDate = checkOut ?? DateTime.Today.AddDays(1)
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateBookingViewModel model, CancellationToken cancellationToken)
    {
        if (model.CheckOutDate <= model.CheckInDate)
            ModelState.AddModelError("", "Check-out date must be after check-in date.");

        if (ModelState.IsValid)
        {
            var request = new CreateBookingRequest(
                model.GuestName!, model.GuestEmail!, model.RoomId,
                model.CheckInDate, model.CheckOutDate);
            var result = await _bookingService.CreateBookingAsync(request, cancellationToken);
            if (result.Success)
                return RedirectToAction(nameof(Index));
            ModelState.AddModelError("", result.ErrorMessage ?? "Booking failed.");
        }

        var room = await _bookingService.GetRoomByIdAsync(model.RoomId, cancellationToken);
        ViewBag.Room = room;
        return View(model);
    }
}

public class CreateBookingViewModel
{
    [Required(ErrorMessage = "Guest name is required.")]
    public string? GuestName { get; set; }
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress]
    public string? GuestEmail { get; set; }
    public int RoomId { get; set; }
    public DateTime CheckInDate { get; set; } = DateTime.Today;
    public DateTime CheckOutDate { get; set; } = DateTime.Today.AddDays(1);
}
