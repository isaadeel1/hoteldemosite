using HotelBookingSystemAPI.Core.DTOs;
using HotelBookingSystemAPI.Core.Services;
using HotelBookingSystemAPI.Core.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace HotelBookingSystemAPI.Core.Tests;

public class RoomsControllerTests
{
    [Fact]
    public async Task GetById_WhenRoomExists_ReturnsOk()
    {
        var room = new RoomDto(1, 1, "101", "Standard", 99m, "Test Hotel");
        var mockService = new Mock<IBookingService>();
        mockService.Setup(s => s.GetRoomByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(room);

        var controller = new RoomsController(mockService.Object);

        var result = await controller.GetById(1, CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(room, okResult.Value);
    }

    [Fact]
    public async Task GetById_WhenRoomMissing_ReturnsNotFound()
    {
        var mockService = new Mock<IBookingService>();
        mockService.Setup(s => s.GetRoomByIdAsync(999, It.IsAny<CancellationToken>())).ReturnsAsync((RoomDto?)null);

        var controller = new RoomsController(mockService.Object);

        var result = await controller.GetById(999, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }
}
