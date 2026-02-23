using HotelBookingSystemAPI.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingSystemAPI.Core.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public RoomsController(IBookingService bookingService) => _bookingService = bookingService;

    [HttpGet]
    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var rooms = await _bookingService.GetAllRoomsAsync(cancellationToken);
        return Ok(rooms);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var room = await _bookingService.GetRoomByIdAsync(id, cancellationToken);
        return room is null ? NotFound() : Ok(room);
    }
}
