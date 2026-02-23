using HotelBookingSystemAPI.Core.DataLayer;
using HotelBookingSystemAPI.Core.DTOs;
using HotelBookingSystemAPI.Core.Models;
using HotelBookingSystemAPI.Core.Services;
using Moq;
using Xunit;

namespace HotelBookingSystemAPI.Core.Tests;

public class BookingServiceTests
{
    private readonly Mock<IRoomRepository> _roomRepo;
    private readonly Mock<IBookingRepository> _bookingRepo;
    private readonly BookingService _sut;

    public BookingServiceTests()
    {
        _roomRepo = new Mock<IRoomRepository>();
        _bookingRepo = new Mock<IBookingRepository>();
        _sut = new BookingService(_roomRepo.Object, _bookingRepo.Object);
    }

    [Fact]
    public async Task GetRoomByIdAsync_WhenRoomExists_ReturnsRoomDto()
    {
        var room = new Room { Id = 1, HotelId = 1, Number = "101", RoomType = "Standard", PricePerNight = 99m, Hotel = new Hotel { Name = "Test Hotel" } };
        _roomRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(room);

        var result = await _sut.GetRoomByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("101", result.Number);
    }

    [Fact]
    public async Task GetRoomByIdAsync_WhenRoomMissing_ReturnsNull()
    {
        _roomRepo.Setup(r => r.GetByIdAsync(999, It.IsAny<CancellationToken>())).ReturnsAsync((Room?)null);

        var result = await _sut.GetRoomByIdAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateBookingAsync_WhenGuestNameEmpty_ReturnsError()
    {
        var request = new CreateBookingRequest("", "a@b.com", 1, DateTime.Today.AddDays(1), DateTime.Today.AddDays(2));

        var result = await _sut.CreateBookingAsync(request);

        Assert.False(result.Success);
        Assert.Equal("Guest name is required.", result.ErrorMessage);
        _roomRepo.Verify(r => r.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateBookingAsync_WhenGuestNameWhitespace_ReturnsError()
    {
        var request = new CreateBookingRequest("   ", "a@b.com", 1, DateTime.Today.AddDays(1), DateTime.Today.AddDays(2));

        var result = await _sut.CreateBookingAsync(request);

        Assert.False(result.Success);
        Assert.Equal("Guest name is required.", result.ErrorMessage);
    }

    [Fact]
    public async Task CreateBookingAsync_WhenGuestEmailEmpty_ReturnsError()
    {
        var request = new CreateBookingRequest("Jane Doe", "", 1, DateTime.Today.AddDays(1), DateTime.Today.AddDays(2));

        var result = await _sut.CreateBookingAsync(request);

        Assert.False(result.Success);
        Assert.Equal("Guest email is required.", result.ErrorMessage);
    }

    [Fact]
    public async Task CreateBookingAsync_WhenCheckOutBeforeOrEqualCheckIn_ReturnsError()
    {
        var checkIn = DateTime.Today.AddDays(2);
        var request = new CreateBookingRequest("Jane", "j@x.com", 1, checkIn, checkIn);

        var result = await _sut.CreateBookingAsync(request);

        Assert.False(result.Success);
        Assert.Equal("Check-out date must be after check-in date.", result.ErrorMessage);
    }

    [Fact]
    public async Task CreateBookingAsync_WhenCheckInInPast_ReturnsError()
    {
        var request = new CreateBookingRequest("Jane", "j@x.com", 1, DateTime.Today.AddDays(-1), DateTime.Today);

        var result = await _sut.CreateBookingAsync(request);

        Assert.False(result.Success);
        Assert.Equal("Check-in date cannot be in the past.", result.ErrorMessage);
    }

    [Fact]
    public async Task CreateBookingAsync_WhenRoomNotFound_ReturnsError()
    {
        var request = new CreateBookingRequest("Jane", "j@x.com", 99, DateTime.Today.AddDays(1), DateTime.Today.AddDays(2));
        _roomRepo.Setup(r => r.GetByIdAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync((Room?)null);

        var result = await _sut.CreateBookingAsync(request);

        Assert.False(result.Success);
        Assert.Equal("Room not found.", result.ErrorMessage);
    }

    [Fact]
    public async Task CreateBookingAsync_WhenRoomHasOverlappingBooking_ReturnsError()
    {
        var room = new Room { Id = 1, HotelId = 1, Number = "101", RoomType = "Standard", PricePerNight = 99m };
        var request = new CreateBookingRequest("Jane", "j@x.com", 1, DateTime.Today.AddDays(1), DateTime.Today.AddDays(3));
        _roomRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(room);
        _bookingRepo.Setup(b => b.HasOverlappingBookingAsync(1, request.CheckInDate, request.CheckOutDate, null, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var result = await _sut.CreateBookingAsync(request);

        Assert.False(result.Success);
        Assert.Equal("Room is not available for the selected dates.", result.ErrorMessage);
        _bookingRepo.Verify(b => b.AddAsync(It.IsAny<Booking>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateBookingAsync_WhenValid_CreatesBookingAndReturnsSuccess()
    {
        var room = new Room { Id = 1, HotelId = 1, Number = "101", RoomType = "Standard", PricePerNight = 99m, Hotel = new Hotel { Name = "Test Hotel", City = "London" } };
        var request = new CreateBookingRequest("  Jane Doe  ", "jane@example.com", 1, DateTime.Today.AddDays(1), DateTime.Today.AddDays(3));
        _roomRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(room);
        _bookingRepo.Setup(b => b.HasOverlappingBookingAsync(1, request.CheckInDate, request.CheckOutDate, null, It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var createdBooking = new Booking
        {
            Id = 10,
            GuestName = "Jane Doe",
            GuestEmail = "jane@example.com",
            RoomId = 1,
            CheckInDate = request.CheckInDate.Date,
            CheckOutDate = request.CheckOutDate.Date
        };
        _bookingRepo.Setup(b => b.AddAsync(It.IsAny<Booking>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(createdBooking);

        var result = await _sut.CreateBookingAsync(request);

        Assert.True(result.Success);
        Assert.NotNull(result.Booking);
        Assert.Equal(10, result.Booking.Id);
        Assert.Equal("Jane Doe", result.Booking.GuestName);
        Assert.Equal("jane@example.com", result.Booking.GuestEmail);
        Assert.Equal("101", result.Booking.RoomNumber);
        Assert.Equal("Test Hotel", result.Booking.HotelName);
        _bookingRepo.Verify(b => b.AddAsync(It.Is<Booking>(x =>
            x.GuestName == "Jane Doe" &&
            x.GuestEmail == "jane@example.com" &&
            x.RoomId == 1), It.IsAny<CancellationToken>()), Times.Once);
    }
}
