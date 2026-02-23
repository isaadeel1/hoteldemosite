using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingSystem.Core.Controllers;

[AllowAnonymous]
public class RoomsController : Controller
{
    public IActionResult Index()
    {
        return RedirectToAction("Index", "Home");
    }
}
