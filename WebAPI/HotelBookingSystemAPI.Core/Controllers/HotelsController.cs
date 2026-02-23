using HotelBookingSystemAPI.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingSystemAPI.Core.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class HotelsController : ControllerBase
{
    private readonly IHotelService _hotelService;

    public HotelsController(IHotelService hotelService) => _hotelService = hotelService;

    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] string? city, [FromQuery] DateTime? checkIn, [FromQuery] DateTime? checkOut, CancellationToken cancellationToken)
    {
        var results = await _hotelService.SearchHotelsAsync(city, checkIn, checkOut, cancellationToken);
        return Ok(results);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var hotel = await _hotelService.GetHotelByIdAsync(id, cancellationToken);
        return hotel is null ? NotFound() : Ok(hotel);
    }

    [HttpGet("{id:int}/rooms")]
    public async Task<IActionResult> GetRooms(int id, [FromQuery] DateTime checkIn, [FromQuery] DateTime checkOut, CancellationToken cancellationToken)
    {
        if (checkOut <= checkIn)
            return BadRequest(new { message = "Check-out must be after check-in." });
        var rooms = await _hotelService.GetAvailableRoomsAsync(id, checkIn, checkOut, cancellationToken);
        return Ok(rooms);
    }
}
