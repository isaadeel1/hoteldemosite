namespace HotelBookingSystemAPI.Core.Models;

public class Hotel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public string? Postcode { get; set; }
    public string? Address { get; set; }

    public ICollection<Room> Rooms { get; set; } = new List<Room>();
}
