namespace HotelBookingSystem.Core.Models;

public record LoginResponse(string Token, string Email, IReadOnlyList<string> Roles, DateTime ExpiresAt);
