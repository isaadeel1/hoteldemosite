using HotelBookingSystem.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingSystem.Core.Controllers;

[AllowAnonymous]
public class HotelsController : Controller
{
    private readonly IHotelService _hotelService;

    public HotelsController(IHotelService hotelService) => _hotelService = hotelService;

    [HttpGet]
    public async Task<IActionResult> Search(string? city, DateTime? checkIn, DateTime? checkOut, CancellationToken cancellationToken)
    {
        var results = await _hotelService.SearchHotelsAsync(city, checkIn, checkOut, cancellationToken);
        ViewBag.City = city;
        ViewBag.CheckIn = checkIn;
        ViewBag.CheckOut = checkOut;
        return View("SearchResults", results);
    }

    [HttpGet]
    public async Task<IActionResult> Detail(int id, DateTime? checkIn, DateTime? checkOut, CancellationToken cancellationToken)
    {
        var hotel = await _hotelService.GetHotelByIdAsync(id, cancellationToken);
        if (hotel is null) return NotFound();

        var checkInDate = checkIn ?? DateTime.Today;
        var checkOutDate = checkOut ?? DateTime.Today.AddDays(1);
        if (checkOutDate <= checkInDate) checkOutDate = checkInDate.AddDays(1);

        var rooms = await _hotelService.GetAvailableRoomsAsync(id, checkInDate, checkOutDate, cancellationToken);

        ViewBag.Hotel = hotel;
        ViewBag.Rooms = rooms;
        ViewBag.CheckIn = checkInDate;
        ViewBag.CheckOut = checkOutDate;
        return View();
    }
}
