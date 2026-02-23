using HotelBookingSystem.Core.DataLayer;
using HotelBookingSystem.Core.Models;
using HotelBookingSystem.Core.Services;
using Moq;
using Xunit;

namespace HotelBookingSystem.Core.Tests;

public class BookingServiceTests
{
    private readonly Mock<IBookingDataAccess> _dataAccess;
    private readonly BookingService _sut;

    public BookingServiceTests()
    {
        _dataAccess = new Mock<IBookingDataAccess>();
        _sut = new BookingService(_dataAccess.Object);
    }

    [Fact]
    public async Task GetRoomsAsync_DelegatesToDataAccess_ReturnsResult()
    {
        var rooms = new List<RoomDto> { new(1, 1, "101", "Standard", 99m, null) };
        _dataAccess.Setup(d => d.GetRoomsAsync(It.IsAny<CancellationToken>())).ReturnsAsync(rooms);

        var result = await _sut.GetRoomsAsync();

        Assert.Single(result);
        Assert.Equal("101", result[0].Number);
        _dataAccess.Verify(d => d.GetRoomsAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetRoomByIdAsync_DelegatesToDataAccess_ReturnsResult()
    {
        var room = new RoomDto(1, 1, "101", "Standard", 99m, null);
        _dataAccess.Setup(d => d.GetRoomByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(room);

        var result = await _sut.GetRoomByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        _dataAccess.Verify(d => d.GetRoomByIdAsync(1, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetBookingsAsync_DelegatesToDataAccess_ReturnsResult()
    {
        var bookings = new List<BookingDto>
        {
            new(1, "Jane", "j@x.com", DateTime.Today, DateTime.Today.AddDays(1), 1, "101")
        };
        _dataAccess.Setup(d => d.GetBookingsAsync(It.IsAny<CancellationToken>())).ReturnsAsync(bookings);

        var result = await _sut.GetBookingsAsync();

        Assert.Single(result);
        Assert.Equal("Jane", result[0].GuestName);
        _dataAccess.Verify(d => d.GetBookingsAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateBookingAsync_DelegatesToDataAccess_ReturnsResult()
    {
        var request = new CreateBookingRequest("Jane", "j@x.com", 1, DateTime.Today.AddDays(1), DateTime.Today.AddDays(2));
        var successResult = new CreateBookingResult(true, new BookingDto(1, "Jane", "j@x.com", request.CheckInDate, request.CheckOutDate, 1, "101", null, null));
        _dataAccess.Setup(d => d.CreateBookingAsync(request, It.IsAny<CancellationToken>())).ReturnsAsync(successResult);

        var result = await _sut.CreateBookingAsync(request);

        Assert.True(result.Success);
        Assert.NotNull(result.Booking);
        _dataAccess.Verify(d => d.CreateBookingAsync(request, It.IsAny<CancellationToken>()), Times.Once);
    }
}
