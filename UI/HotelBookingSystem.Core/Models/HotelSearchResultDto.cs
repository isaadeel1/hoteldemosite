namespace HotelBookingSystem.Core.Models;

public record HotelSearchResultDto(
    int Id,
    string Name,
    string City,
    string Region,
    decimal FromPricePerNight,
    int AvailableRoomCount
);
