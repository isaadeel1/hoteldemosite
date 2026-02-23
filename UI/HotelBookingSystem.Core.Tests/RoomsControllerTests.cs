using HotelBookingSystem.Core.Controllers;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace HotelBookingSystem.Core.Tests;

public class RoomsControllerTests
{
    [Fact]
    public void Index_RedirectsToHome()
    {
        var controller = new RoomsController();

        var result = controller.Index();

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
        Assert.Equal("Home", redirect.ControllerName);
    }
}
